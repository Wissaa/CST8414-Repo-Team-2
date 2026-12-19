using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/issues")]
public class IssuesController(IDatabaseService db) : DatabaseController(db)
{
    public record Request(
        [StringLength(50)] string SuiteId,
        [StringLength(50)] string Id,
        [StringLength(50)] string Category,
        [StringLength(20)] string Severity,
        string Description,
        long CreatedAt,
        bool IsResolved
    );

    [HttpGet]
    public Task<IActionResult> GetAll(string? suiteId = null) =>
        Query("SELECT * FROM issues WHERE (@suiteId IS NULL OR suiteId = @suiteId) ORDER BY suiteId, `id`",
            false, ("@suiteId", suiteId));

    [HttpGet("{suiteId}/{id}")]
    public Task<IActionResult> GetById(string suiteId, string id) =>
        Query("SELECT * FROM issues WHERE `suiteId` = @suiteId AND `id` = @id", true, ("@suiteId", suiteId), ("@id", id));

    [HttpPost]
    public async Task<IActionResult> Create(Request request)
    {
        if (string.IsNullOrWhiteSpace(request.SuiteId)) return BadRequest("suiteId must not be empty.");
        if (string.IsNullOrWhiteSpace(request.Id)) return BadRequest("id must not be empty.");
        await Execute("""
            INSERT INTO issues (`suiteId`, `id`, `category`, `severity`, `description`, `createdAt`, `isResolved`)
            VALUES (@suiteId, @id, @category, @severity, @description, @createdAt, @isResolved)
            """,
            ("@suiteId", request.SuiteId),
            ("@id", request.Id),
            ("@category", request.Category),
            ("@severity", request.Severity),
            ("@description", request.Description),
            ("@createdAt", request.CreatedAt),
            ("@isResolved", request.IsResolved));
        return CreatedAtAction(nameof(GetById), new { suiteId = request.SuiteId, id = request.Id }, new { suiteId = request.SuiteId, id = request.Id });
    }

    [HttpPut("{suiteId}/{id}")]
    public async Task<IActionResult> Update(string suiteId, string id, Request request)
    {
        if (!string.Equals(suiteId, request.SuiteId, StringComparison.Ordinal) || !string.Equals(id, request.Id, StringComparison.Ordinal))
            return BadRequest("Primary keys in the body must match the route.");
        if (string.IsNullOrWhiteSpace(request.SuiteId)) return BadRequest("suiteId must not be empty.");
        if (string.IsNullOrWhiteSpace(request.Id)) return BadRequest("id must not be empty.");
        var affected = await Execute("""
            UPDATE issues SET `category` = @category, `severity` = @severity, `description` = @description, `createdAt` = @createdAt, `isResolved` = @isResolved
            WHERE `suiteId` = @suiteId AND `id` = @id
            """,
            ("@category", request.Category),
            ("@severity", request.Severity),
            ("@description", request.Description),
            ("@createdAt", request.CreatedAt),
            ("@isResolved", request.IsResolved),
            ("@suiteId", suiteId), ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{suiteId}/{id}")]
    public async Task<IActionResult> Delete(string suiteId, string id)
    {
        var affected = await Execute("DELETE FROM issues WHERE `suiteId` = @suiteId AND `id` = @id", ("@suiteId", suiteId), ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }
}
