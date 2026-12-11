using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/lookups")]
public class LookupsController(DatabaseService db) : DatabaseController(db)
{
    [HttpGet]
    public Task<IActionResult> GetAll(string? type = null) =>
        Query("""
            SELECT id, type, name, sortorder AS sortOrder, active FROM LookupValue WHERE (@type IS NULL OR type = @type) ORDER BY id
            """, false, ("@type", type));

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT id, type, name, sortorder AS sortOrder, active FROM LookupValue WHERE id = @id
            """, true, ("@id", id));

}
