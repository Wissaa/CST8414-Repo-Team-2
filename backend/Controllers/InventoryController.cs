using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/inventory")]
[Route("api/inventory-items")]
public class InventoryController(IDatabaseService db) : DatabaseController(db)
{
    public record Request(
        [StringLength(50)] string SuiteId,
        [StringLength(100)] string Name,
        int Expected,
        int Counted,
        int Position
    );

    [HttpGet]
    public Task<IActionResult> GetAll(string? suiteId = null) =>
        Query("SELECT * FROM inventory_items WHERE (@suiteId IS NULL OR suiteId = @suiteId) ORDER BY suiteId, `name`",
            false, ("@suiteId", suiteId));

    [HttpGet("{suiteId}/{name}")]
    public Task<IActionResult> GetById(string suiteId, string name) =>
        Query("SELECT * FROM inventory_items WHERE `suiteId` = @suiteId AND `name` = @name", true, ("@suiteId", suiteId), ("@name", name));

    [HttpPost]
    public async Task<IActionResult> Create(Request request)
    {
        if (string.IsNullOrWhiteSpace(request.SuiteId)) return BadRequest("suiteId must not be empty.");
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("name must not be empty.");
        await Execute("""
            INSERT INTO inventory_items (`suiteId`, `name`, `expected`, `counted`, `position`)
            VALUES (@suiteId, @name, @expected, @counted, @position)
            """,
            ("@suiteId", request.SuiteId),
            ("@name", request.Name),
            ("@expected", request.Expected),
            ("@counted", request.Counted),
            ("@position", request.Position));
        return CreatedAtAction(nameof(GetById), new { suiteId = request.SuiteId, name = request.Name }, new { suiteId = request.SuiteId, name = request.Name });
    }

    [HttpPut("{suiteId}/{name}")]
    public async Task<IActionResult> Update(string suiteId, string name, Request request)
    {
        if (!string.Equals(suiteId, request.SuiteId, StringComparison.Ordinal) || !string.Equals(name, request.Name, StringComparison.Ordinal))
            return BadRequest("Primary keys in the body must match the route.");
        if (string.IsNullOrWhiteSpace(request.SuiteId)) return BadRequest("suiteId must not be empty.");
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("name must not be empty.");
        var affected = await Execute("""
            UPDATE inventory_items SET `expected` = @expected, `counted` = @counted, `position` = @position
            WHERE `suiteId` = @suiteId AND `name` = @name
            """,
            ("@expected", request.Expected),
            ("@counted", request.Counted),
            ("@position", request.Position),
            ("@suiteId", suiteId), ("@name", name));
        return affected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{suiteId}/{name}")]
    public async Task<IActionResult> Delete(string suiteId, string name)
    {
        var affected = await Execute("DELETE FROM inventory_items WHERE `suiteId` = @suiteId AND `name` = @name", ("@suiteId", suiteId), ("@name", name));
        return affected == 0 ? NotFound() : NoContent();
    }
}
