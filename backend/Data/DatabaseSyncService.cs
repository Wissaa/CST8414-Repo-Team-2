using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using MySqlConnector;

namespace CST8414.Backend.Data;

/// <summary>
/// Manual, three-way synchronization of the tables backing the seven CRUD APIs.
/// Run against a development database with the API stopped.
/// </summary>
public sealed class DatabaseSyncService(
    DatabaseService mysql,
    SqliteDatabaseService sqlite)
{
    // Parent tables precede dependent tables. Deletes use the reverse order.
    private static readonly (string Table, string Key)[] Tables =
    [
        ("LookupValue", "id"),
        ("Property", "id"),
        ("Suite", "id"),
        ("Amenity", "id"),
        ("InventoryProduct", "id"),
        ("ActivityBase", "id"),
        ("ActivityHouseKeeping", "activityid"),
        ("ServiceCase", "id")
    ];

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Column(string Name, string Type);
    private sealed record Row(string?[] Values, string Hash);
    private sealed record TablePlan(
        string Table, string Key, Column[] Columns,
        Dictionary<long, Row> Local, Dictionary<long, Row> Remote,
        Dictionary<long, string> Baseline);

    private enum Direction { None, ToLocal, ToRemote, Conflict }

    private sealed record Change(TablePlan Table, long Id, Direction Direction, Row? Source);
    public sealed record Conflict(string Table, long Id);
    public sealed record SyncResult(
        bool Applied, bool IdenticalBeforeSync, int Unchanged,
        int Pulls, int Pushes, int LocalDeletes, int RemoteDeletes,
        IReadOnlyList<Conflict> Conflicts);

    public async Task<SyncResult> RunAsync(bool apply = false)
    {
        await using var local = sqlite.GetConnection();
        await using var remote = mysql.GetConnection();
        await local.OpenAsync();
        await remote.OpenAsync();

        // Use one transaction per database. FOR UPDATE locks the MySQL
        // rows during reconciliation. Do not run simultaneous API writes.
        await using var localTx = await local.BeginTransactionAsync();
        await using var remoteTx = await remote.BeginTransactionAsync(IsolationLevel.RepeatableRead);

        await Execute(local, localTx, """
            CREATE TABLE IF NOT EXISTS __SyncBaseline (
                table_name TEXT NOT NULL,
                row_id INTEGER NOT NULL,
                fingerprint TEXT NOT NULL,
                PRIMARY KEY (table_name, row_id)
            )
            """);

        await Execute(local, localTx, """
            CREATE TABLE IF NOT EXISTS __SyncTarget (
                id INTEGER PRIMARY KEY CHECK (id = 1),
                target TEXT NOT NULL
            )
            """);

        var cs = new MySqlConnectionStringBuilder(remote.ConnectionString);
        var target = $"{cs.Server}:{cs.Port}/{cs.Database}";
        var previousTarget = await Scalar(local, localTx,
            "SELECT target FROM __SyncTarget WHERE id = 1");
        if (previousTarget is not null && previousTarget != DBNull.Value &&
            !string.Equals(Convert.ToString(previousTarget), target, StringComparison.Ordinal))
            throw new InvalidOperationException(
                "This SQLite sync baseline belongs to a different MySQL target. Use a separate SQLite file.");

        var plans = new List<TablePlan>();
        var changes = new List<Change>();
        var conflicts = new List<Conflict>();
        int unchanged = 0;

        foreach (var (table, key) in Tables)
        {
            var columns = await ReadColumns(remote, remoteTx, table, key);
            await ValidateLocalSchema(local, localTx, table, key, columns);
            var localRows = await ReadRows(local, localTx, table, key, columns, false);
            var remoteRows = await ReadRows(remote, remoteTx, table, key, columns, true);
            var baseline = await ReadBaseline(local, localTx, table);
            var plan = new TablePlan(table, key, columns, localRows, remoteRows, baseline);
            plans.Add(plan);

            foreach (long id in localRows.Keys.Union(remoteRows.Keys).Union(baseline.Keys).OrderBy(x => x))
            {
                localRows.TryGetValue(id, out var l);
                remoteRows.TryGetValue(id, out var r);
                baseline.TryGetValue(id, out var b);

                var direction = Decide(l?.Hash, r?.Hash, b);
                switch (direction)
                {
                    case Direction.None:
                        unchanged++;
                        break;
                    case Direction.Conflict:
                        conflicts.Add(new Conflict(table, id));
                        break;
                    case Direction.ToLocal:
                        changes.Add(new Change(plan, id, direction, r));
                        break;
                    case Direction.ToRemote:
                        changes.Add(new Change(plan, id, direction, l));
                        break;
                }
            }
        }

        var result = new SyncResult(
            false, changes.Count == 0 && conflicts.Count == 0, unchanged,
            changes.Count(c => c.Direction == Direction.ToLocal && c.Source is not null),
            changes.Count(c => c.Direction == Direction.ToRemote && c.Source is not null),
            changes.Count(c => c.Direction == Direction.ToLocal && c.Source is null),
            changes.Count(c => c.Direction == Direction.ToRemote && c.Source is null),
            conflicts);

        // Check mode is a true dry run. On conflict, apply nothing.
        if (!apply || conflicts.Count > 0)
            return result;

        // Insert/update parent records before children.
        foreach (var change in changes.Where(c => c.Source is not null))
            await ApplyChange(change, local, localTx, remote, remoteTx);

        // Delete children before parents.
        foreach (var change in changes.Where(c => c.Source is null).Reverse())
            await ApplyChange(change, local, localTx, remote, remoteTx);

        // Re-read both sides before establishing the baseline. This also
        // detects unexpected database coercion, truncation or trigger changes.
        foreach (var plan in plans)
        {
            var l = await ReadRows(local, localTx, plan.Table, plan.Key, plan.Columns, false);
            var r = await ReadRows(remote, remoteTx, plan.Table, plan.Key, plan.Columns, true);

            if (l.Count != r.Count || l.Any(p => !r.TryGetValue(p.Key, out var row) || row.Hash != p.Value.Hash))
                throw new InvalidOperationException($"Verification failed for {plan.Table}; synchronization was not committed.");

            await Execute(local, localTx,
                "DELETE FROM __SyncBaseline WHERE table_name = @table", ("@table", plan.Table));
            foreach (var (id, row) in l)
                await Execute(local, localTx, """
                    INSERT INTO __SyncBaseline (table_name, row_id, fingerprint)
                    VALUES (@table, @id, @hash)
                    """, ("@table", plan.Table), ("@id", id), ("@hash", row.Hash));
        }

        await Execute(local, localTx, """
            INSERT INTO __SyncTarget (id, target) VALUES (1, @target)
            ON CONFLICT(id) DO UPDATE SET target = excluded.target
            """, ("@target", target));

        // There is no distributed transaction here. Commit MySQL first;
        // the SQLite baseline is committed only after remote success.
        await remoteTx.CommitAsync();
        await localTx.CommitAsync();
        return result with { Applied = true };
    }

    private static Direction Decide(string? local, string? remote, string? baseline)
    {
        if (local == remote) return Direction.None;
        if (local == baseline) return Direction.ToLocal;
        if (remote == baseline) return Direction.ToRemote;
        return Direction.Conflict;
    }

    private static async Task<Column[]> ReadColumns(
        DbConnection connection, DbTransaction tx, string table, string key)
    {
        await using (var engine = Command(connection, tx, """
            SELECT ENGINE FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @table
            """, ("@table", table)))
        {
            var name = Convert.ToString(await engine.ExecuteScalarAsync(), Invariant);
            if (!string.Equals(name, "InnoDB", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Expected an InnoDB table: {table}");
        }

        await using var command = Command(connection, tx, """
            SELECT COLUMN_NAME, DATA_TYPE, COLUMN_KEY
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @table
            ORDER BY ORDINAL_POSITION
            """, ("@table", table));
        await using var reader = await command.ExecuteReaderAsync();
        var columns = new List<Column>();
        var keys = new List<string>();

        while (await reader.ReadAsync())
        {
            string name = reader.GetString(0);
            columns.Add(new Column(name, reader.GetString(1).ToLowerInvariant()));
            if (reader.GetString(2) == "PRI") keys.Add(name);
        }

        if (keys.Count != 1 || !string.Equals(keys[0], key, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Unexpected primary key or missing table: {table}");

        return columns.ToArray();
    }

    private static async Task ValidateLocalSchema(
        DbConnection connection, DbTransaction tx, string table, string key, Column[] columns)
    {
        await using var command = Command(connection, tx, $"PRAGMA table_info({Quote(table)})");
        await using var reader = await command.ExecuteReaderAsync();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var keys = new List<string>();
        while (await reader.ReadAsync())
        {
            var name = reader.GetString(1);
            names.Add(name);
            if (Convert.ToInt64(reader.GetValue(5)) != 0) keys.Add(name);
        }

        if (!names.SetEquals(columns.Select(c => c.Name)) || keys.Count != 1 ||
            !string.Equals(keys[0], key, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"SQLite and MySQL schemas differ for {table}.");
    }

    private static async Task<Dictionary<long, Row>> ReadRows(
        DbConnection connection, DbTransaction tx, string table, string key,
        Column[] columns, bool remote)
    {
        var projection = string.Join(", ", columns.Select(c => Quote(c.Name)));
        var sql = $"SELECT {projection} FROM {Quote(table)}" + (remote ? " FOR UPDATE" : "");
        await using var command = Command(connection, tx, sql);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new Dictionary<long, Row>();
        int keyIndex = Array.FindIndex(columns, c =>
            string.Equals(c.Name, key, StringComparison.OrdinalIgnoreCase));

        while (await reader.ReadAsync())
        {
            var values = new string?[columns.Length];
            for (int i = 0; i < columns.Length; i++)
                values[i] = reader.IsDBNull(i) ? null : Normalize(reader.GetValue(i), columns[i].Type);

            long id = long.Parse(values[keyIndex]!, Invariant);
            if (id <= 0)
                throw new InvalidOperationException($"Non-positive ID not supported in {table}.");

            string hash = Convert.ToHexString(
                SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(values)));
            rows.Add(id, new Row(values, hash));
        }

        return rows;
    }

    // Normalize according to MySQL column types, not provider-specific CLR types.
    private static string Normalize(object value, string type)
    {
        return type switch
        {
            "bit" or "tinyint" or "smallint" or "mediumint" or "int" or "bigint" =>
                Convert.ToInt64(value, Invariant).ToString(Invariant),
            "decimal" or "numeric" =>
                Convert.ToDecimal(value, Invariant).ToString("G29", Invariant),
            "date" => AsDate(value).ToString("yyyy-MM-dd", Invariant),
            "datetime" or "timestamp" =>
                AsDate(value).ToString("yyyy-MM-dd HH:mm:ss.fffffff", Invariant),
            "varchar" or "char" or "text" or "tinytext" or "mediumtext" or "longtext" =>
                Convert.ToString(value, Invariant)!,
            _ => throw new NotSupportedException($"Unsupported sync column type: {type}")
        };
    }

    private static DateTime AsDate(object value) =>
        value is DateTime date ? date :
        DateTime.Parse(Convert.ToString(value, Invariant)!, Invariant);

    private static object? ParameterValue(string? value, string type, bool remote)
    {
        if (value is null) return null;
        return type switch
        {
            "bit" or "tinyint" or "smallint" or "mediumint" or "int" or "bigint" =>
                long.Parse(value, Invariant),
            "decimal" or "numeric" => decimal.Parse(value, NumberStyles.Float, Invariant),
            "date" or "datetime" or "timestamp" when remote => AsDate(value),
            _ => value
        };
    }

    private static async Task<Dictionary<long, string>> ReadBaseline(
        DbConnection connection, DbTransaction tx, string table)
    {
        await using var command = Command(connection, tx,
            "SELECT row_id, fingerprint FROM __SyncBaseline WHERE table_name = @table",
            ("@table", table));
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new Dictionary<long, string>();
        while (await reader.ReadAsync())
            rows.Add(reader.GetInt64(0), reader.GetString(1));
        return rows;
    }

    private static async Task ApplyChange(
        Change change, DbConnection local, DbTransaction localTx,
        DbConnection remote, DbTransaction remoteTx)
    {
        bool toRemote = change.Direction == Direction.ToRemote;
        var connection = toRemote ? remote : local;
        var tx = toRemote ? remoteTx : localTx;
        var plan = change.Table;
        var targetRows = toRemote ? plan.Remote : plan.Local;

        if (change.Source is null)
        {
            await Execute(connection, tx,
                $"DELETE FROM {Quote(plan.Table)} WHERE {Quote(plan.Key)} = @id", ("@id", change.Id));
            return;
        }

        var parameters = plan.Columns.Select((c, i) =>
            (Name: $"@p{i}", Value: ParameterValue(change.Source.Values[i], c.Type, toRemote))).ToArray();

        if (targetRows.ContainsKey(change.Id))
        {
            var set = string.Join(", ", plan.Columns.Select((c, i) => (c, i))
                .Where(p => !string.Equals(p.c.Name, plan.Key, StringComparison.OrdinalIgnoreCase))
                .Select(p => $"{Quote(p.c.Name)} = @p{p.i}"));
            int keyIndex = Array.FindIndex(plan.Columns, c =>
                string.Equals(c.Name, plan.Key, StringComparison.OrdinalIgnoreCase));

            await Execute(connection, tx,
                $"UPDATE {Quote(plan.Table)} SET {set} WHERE {Quote(plan.Key)} = @p{keyIndex}", parameters);
        }
        else
        {
            string names = string.Join(", ", plan.Columns.Select(c => Quote(c.Name)));
            string markers = string.Join(", ", parameters.Select(p => p.Name));
            await Execute(connection, tx,
                $"INSERT INTO {Quote(plan.Table)} ({names}) VALUES ({markers})", parameters);
        }
    }

    private static string Quote(string identifier) => "`" + identifier.Replace("`", "``") + "`";

    private static DbCommand Command(
        DbConnection connection, DbTransaction tx, string sql,
        params (string Name, object? Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.Transaction = tx;
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
        return command;
    }

    private static async Task Execute(
        DbConnection connection, DbTransaction tx, string sql,
        params (string Name, object? Value)[] parameters)
    {
        await using var command = Command(connection, tx, sql, parameters);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<object?> Scalar(
        DbConnection connection, DbTransaction tx, string sql)
    {
        await using var command = Command(connection, tx, sql);
        return await command.ExecuteScalarAsync();
    }
}
