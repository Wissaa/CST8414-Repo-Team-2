using Microsoft.Data.Sqlite;

namespace CST8414.Backend.Data;

public class SqliteDatabaseService : IDatabaseService
{
    private readonly string _connectionString;
    private readonly string _schemaPath;

    public SqliteDatabaseService(IConfiguration configuration, IHostEnvironment environment)
    {
        var configured = configuration.GetConnectionString("LocalDB");
        _connectionString = configured ?? new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(environment.ContentRootPath, "housekeeping.db"),
            ForeignKeys = true
        }.ToString();

        _schemaPath = Path.Combine(AppContext.BaseDirectory, "Database", "SQLiteSchema.sql");
    }

    System.Data.Common.DbConnection IDatabaseService.GetConnection() => GetConnection();

    public SqliteConnection GetConnection() => new(_connectionString);

    public void Initialize()
    {
        using var connection = GetConnection();
        connection.Open();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = File.ReadAllText(_schemaPath);
            command.ExecuteNonQuery();
        }

        // Existing local databases may have been created before these console fields existed.
        EnsureColumn(connection, "AppUsers", "Region", "TEXT NOT NULL DEFAULT 'All'");
        EnsureColumn(connection, "AppUsers", "AccountStatus", "TEXT NOT NULL DEFAULT 'Active'");
    }

    private static void EnsureColumn(SqliteConnection connection, string table, string column, string definition)
    {
        using var check = connection.CreateCommand();
        check.CommandText = $"PRAGMA table_info([{table}])";
        using var reader = check.ExecuteReader();
        while (reader.Read())
        {
            if (string.Equals(reader.GetString(1), column, StringComparison.OrdinalIgnoreCase))
                return;
        }
        reader.Close();

        using var alter = connection.CreateCommand();
        alter.CommandText = $"ALTER TABLE [{table}] ADD COLUMN [{column}] {definition}";
        alter.ExecuteNonQuery();
    }
}
