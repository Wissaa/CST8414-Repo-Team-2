using MySqlConnector;

namespace CST8414.Backend.Data;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(IConfiguration configuration)
    {
        _connectionString = configuration
            .GetConnectionString("HousekeepingDB")
            ?? throw new InvalidOperationException(
                "Missing database connection string.");
    }

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(_connectionString);
    }
}
