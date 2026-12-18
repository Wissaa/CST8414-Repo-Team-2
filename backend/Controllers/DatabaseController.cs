
using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;
using System.Data.Common;

namespace CST8414.Backend.Controllers;

public abstract class DatabaseController(IDatabaseService db) : ControllerBase
{
    protected IDatabaseService Db { get; } = db;

    // Add parameters using the database provider's generic API.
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

    // Get the ID of the last inserted record.
    protected static async Task<long> GetLastInsertedId(
        DbConnection connection,
        DbTransaction? transaction = null)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;

        command.CommandText = connection switch
        {
            Microsoft.Data.Sqlite.SqliteConnection
                => "SELECT last_insert_rowid()",

            MySqlConnector.MySqlConnection
                => "SELECT LAST_INSERT_ID()",

            _ => throw new NotSupportedException(
                $"Unsupported database: {connection.GetType().Name}")
        };

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt64(result);
    }

    // Execute SELECT queries.
    protected async Task<IActionResult> Query(
        string sql,
        bool single = false,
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
            {
                row[reader.GetName(i)] =
                    reader.IsDBNull(i) ? null : reader.GetValue(i);
            }

            rows.Add(row);
        }

        if (single)
            return rows.Count == 0 ? NotFound() : Ok(rows[0]);

        return Ok(rows);
    }

    // Execute INSERT, UPDATE and DELETE queries.
    protected async Task<int> Execute(
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        AddParameters(command, parameters);

        return await command.ExecuteNonQueryAsync();
    }

    // Execute commands using an existing generic connection and transaction.
    protected async Task<long> Execute(
        DbConnection connection,
        DbTransaction? transaction,
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        await using var command = connection.CreateCommand();

        command.Transaction = transaction;
        command.CommandText = sql;

        AddParameters(command, parameters);

        await command.ExecuteNonQueryAsync();

        return await GetLastInsertedId(connection, transaction);
    }

    // Insert a record and return its generated ID.
    protected async Task<long> Insert(
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        AddParameters(command, parameters);

        await command.ExecuteNonQueryAsync();

        return await GetLastInsertedId(connection);
    }
}
