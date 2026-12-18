using CST8414.Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CST8414.Backend.Controllers;

// Read-only adapter for the team's Azure schema. Local console authentication
// is intentionally separate; these routes are for development/demo only.
[ApiController]
[Authorize(Roles = "Administrator,Leadership")]
[Route("api/v1/cloud")]
public sealed class CloudDashboardController(
    DatabaseService cloud,
    IWebHostEnvironment environment) : DatabaseController(cloud)
{
    private Task<IActionResult> Read(string sql) =>
        environment.IsDevelopment()
            ? Query(sql)
            : Task.FromResult<IActionResult>(NotFound());

    [HttpGet("suites")]
    public Task<IActionResult> Suites() => Read("""
        SELECT id, name, address, isCompleted, isApproved, priority,
               completedAt, returnNote, assignedTo,
               DATE_FORMAT(scheduledDate, '%Y-%m-%d') AS scheduledDate,
               updatedAt
        FROM suites ORDER BY id
        """);

    [HttpGet("cases")]
    public Task<IActionResult> Cases() => Read("""
        SELECT suiteId, id, category, severity, description, createdAt, isResolved
        FROM issues ORDER BY createdAt DESC
        """);

    [HttpGet("inventory")]
    public Task<IActionResult> Inventory() => Read("""
        SELECT suiteId, name, expected, counted, position
        FROM inventory_items ORDER BY suiteId, position
        """);

    [HttpGet("tasks")]
    public Task<IActionResult> Tasks() => Read("""
        SELECT suiteId, id, title, isCompleted, position
        FROM tasks ORDER BY suiteId, position
        """);
}
