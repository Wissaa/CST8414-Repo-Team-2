using Microsoft.Data.Sqlite;

namespace CST8414.Backend.Data;

public class SqliteDatabaseService : IDatabaseService
{
    private readonly string _connectionString;

    public SqliteDatabaseService(IConfiguration configuration)
    {
        var settings = new SqliteConnectionStringBuilder(
            configuration.GetConnectionString("LocalDB")
            ?? "Data Source=housekeeping-room.db");
        settings.ForeignKeys = true;
        _connectionString = settings.ToString();
    }

    // Equivalent of implementing an interface in java
    System.Data.Common.DbConnection
        IDatabaseService.GetConnection() => GetConnection();
    
    public SqliteConnection GetConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    public void Initialize()
    {
        using var connection = GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory,
                "Database", "SQLiteSchema.sql")
        );

        command.ExecuteNonQuery();
    }
}