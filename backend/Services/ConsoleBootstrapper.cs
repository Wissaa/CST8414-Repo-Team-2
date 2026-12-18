using CST8414.Backend.Data;

namespace CST8414.Backend.Services;

public sealed class ConsoleBootstrapper(IDatabaseService database, PasswordService passwords)
{
    public async Task SeedDevelopmentAccountsAsync()
    {
        await using var connection = database.GetConnection();
        await connection.OpenAsync();
        await using var countCommand = connection.CreateCommand();
        countCommand.CommandText = "SELECT COUNT(*) FROM AppUsers";
        var count = Convert.ToInt32(await countCommand.ExecuteScalarAsync());
        if (count > 0) return;

        await InsertAccount(connection, "Jamie Chen", "admin@demo.com", "Administrator");
        await InsertAccount(connection, "Casey Park", "leader@demo.com", "Leadership");
    }

    private async Task InsertAccount(System.Data.Common.DbConnection connection,
        string name, string email, string role)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO AppUsers (FullName, Email, PasswordHash, Role, IsActive, Region, AccountStatus)
            VALUES (@name, @email, @hash, @role, 1, 'All', 'Active')
            """;
        Add(command, "@name", name);
        Add(command, "@email", email);
        Add(command, "@hash", passwords.HashPassword("1234"));
        Add(command, "@role", role);
        await command.ExecuteNonQueryAsync();
    }

    private static void Add(System.Data.Common.DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
