using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/lookups")]
public class LookupsController(IDatabaseService db) : DatabaseController(db)
{
    public record LookupRequest(
        string Type,
        string Name,
        int SortOrder,
        string Active
    );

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

    [HttpPost]
    public async Task<IActionResult> Create(LookupRequest request)
    {
        var id = await Insert("""
            INSERT INTO LookupValue (`type`, `name`, `sortorder`, `active`)
            VALUES (@type, @name, @sortorder, @active)
            """,
            ("@type", request.Type),
            ("@name", request.Name),
            ("@sortorder", request.SortOrder),
            ("@active", request.Active));
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, LookupRequest request)
    {
        var affected = await Execute("""
            UPDATE LookupValue SET `type` = @type, `name` = @name, `sortorder` = @sortorder, `active` = @active WHERE id = @id
            """,
            ("@type", request.Type),
            ("@name", request.Name),
            ("@sortorder", request.SortOrder),
            ("@active", request.Active), ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var affected = await Execute("DELETE FROM LookupValue WHERE id = @id", ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }
}
