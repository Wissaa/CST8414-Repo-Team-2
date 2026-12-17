using Microsoft.Data.Sqlite;

namespace CST8414.Backend.Data;

public class SqliteDatabaseService
{
    private readonly string _connectionString;

    public SqliteDatabaseService(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("LocalDB")
            ?? "Data Source=housekeeping.db;Foreign Keys=True";
    }

    public SqliteConnection GetConnection()
    {
        return new SqliteConnection(_connectionString);
    }
}