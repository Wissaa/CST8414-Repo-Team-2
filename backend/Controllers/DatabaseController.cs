using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

public abstract class DatabaseController(DatabaseService db) : ControllerBase
{
    protected DatabaseService Db { get; } = db;

    protected async Task<IActionResult> Query(string sql, bool single = false, params (string Name, object? Value)[] parameters)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<Dictionary<string, object?>>();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            rows.Add(row);
        }
        if (single) return rows.Count == 0 ? NotFound() : Ok(rows[0]);
        return Ok(rows);
    }

    protected async Task<int> Execute(
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(
                name, value ?? DBNull.Value);

        return await command.ExecuteNonQueryAsync();
    }

    protected async Task<long> Execute(
        MySqlConnector.MySqlConnection connection,
        MySqlConnector.MySqlTransaction transaction,
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;

        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(
                name, value ?? DBNull.Value);

        await command.ExecuteNonQueryAsync();
        return command.LastInsertedId;
    }
    protected async Task<long> Insert(string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        await command.ExecuteNonQueryAsync();
        return command.LastInsertedId;
    }
}
