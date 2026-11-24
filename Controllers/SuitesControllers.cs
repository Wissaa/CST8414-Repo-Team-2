using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/suites")]
public class SuitesController : ControllerBase
{
    private readonly DatabaseService _db;

    public SuitesController(DatabaseService db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetSuites()
    {
        await using var connection = _db.GetConnection();
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT id, name, bedrooms, bathrooms,
                   propertyid, statusid
            FROM Suite
            """;

        await using var reader =
            await command.ExecuteReaderAsync();

        var suites = new List<object>();

        while (await reader.ReadAsync())
        {
            suites.Add(new
            {
                id = reader.GetInt32(0),
                name = reader.GetString(1),
                bedrooms = reader.GetDecimal(2),
                bathrooms = reader.GetDecimal(3),
                propertyId = reader.IsDBNull(4)
                    ? (int?)null
                    : reader.GetInt32(4),
                statusId = reader.GetInt32(5)
            });
        }

        return Ok(suites);
    }
}