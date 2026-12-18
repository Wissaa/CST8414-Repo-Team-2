using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

public abstract class DatabaseController(IDatabaseService db) : ControllerBase
{
    protected IDatabaseService Db { get; } = db;

    protected static void AddParameters(
        DbCommand command,
        params (string Name, object? Value)[] parameters)
    {
        foreach (var (name, value) in parameters)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }

    protected async Task<IActionResult> Query(
        string sql, bool single = false,
        params (string Name, object? Value)[] parameters)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);

        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<Dictionary<string, object?>>();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = reader.IsDBNull(i)
                    ? null : reader.GetValue(i);
            rows.Add(row);
        }
        if (single) return rows.Count == 0 ? NotFound() : Ok(rows[0]);
        return Ok(rows);
    }

    protected async Task<int> Execute(
        string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();
        return await Execute(connection, null, sql, parameters);
    }

    // Ordinary writes return the number of affected rows.
    protected async Task<int> Execute(
        DbConnection connection, DbTransaction? transaction,
        string sql, params (string Name, object? Value)[] parameters)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        AddParameters(command, parameters);
        return await command.ExecuteNonQueryAsync();
    }

    protected async Task<long> Insert(
        string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();
        return await Insert(connection, null, sql, parameters);
    }

    // The generated ID must be read on the same connection and transaction.
    protected async Task<long> Insert(
        DbConnection connection, DbTransaction? transaction,
        string sql, params (string Name, object? Value)[] parameters)
    {
        await Execute(connection, transaction, sql, parameters);

        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = connection switch
        {
            Microsoft.Data.Sqlite.SqliteConnection => "SELECT last_insert_rowid()",
            MySqlConnector.MySqlConnection => "SELECT LAST_INSERT_ID()",
            _ => throw new NotSupportedException("Unsupported database provider.")
        };

        return Convert.ToInt64(await command.ExecuteScalarAsync());
    }
}
