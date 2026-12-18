using MySqlConnector;

namespace CST8414.Backend.Data;

public class DatabaseService : IDatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(IConfiguration configuration)
    {
        _connectionString = configuration
            .GetConnectionString("HousekeepingDB")
            ?? throw new InvalidOperationException(
                "Missing database connection string.");
        
        var settings = new MySqlConnectionStringBuilder(_connectionString);

        Console.WriteLine(
            $"Connecting to {settings.Server}:{settings.Port}/{settings.Database}");
    }

    // Equivalent of implementing an interface in java
    System.Data.Common.DbConnection
        IDatabaseService.GetConnection() => GetConnection();
    
    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(_connectionString);
    }
}
