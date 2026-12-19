using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/suites")]
public class SuitesController(IDatabaseService db) : DatabaseController(db)
{
    public record Request(
        [StringLength(50)] string Id,
        [StringLength(255)] string Name,
        [StringLength(255)] string Address,
        bool IsCompleted,
        [StringLength(20)] string Priority,
        long? CompletedAt,
        bool IsApproved,
        string? ReturnNote,
        [StringLength(100)] string AssignedTo,
        string ManagerNote,
        string HousekeeperNote,
        string? ScheduledDate,
        long? UpdatedAt
    );

    [HttpGet]
    public Task<IActionResult> GetAll() =>
        Query("SELECT * FROM suites ORDER BY id");

    [HttpGet("{id}")]
    public Task<IActionResult> GetById(string id) =>
        Query("SELECT * FROM suites WHERE `id` = @id", true, ("@id", id));

    [HttpPost]
    public async Task<IActionResult> Create(Request request)
    {
        if (string.IsNullOrWhiteSpace(request.Id)) return BadRequest("id must not be empty.");
        if (request.ScheduledDate is not null && !DateOnly.TryParseExact(request.ScheduledDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            return BadRequest("scheduledDate must be yyyy-MM-dd.");
        await Execute("""
            INSERT INTO suites (`id`, `name`, `address`, `isCompleted`, `priority`, `completedAt`, `isApproved`, `returnNote`, `assignedTo`, `managerNote`, `housekeeperNote`, `scheduledDate`, `updatedAt`)
            VALUES (@id, @name, @address, @isCompleted, @priority, @completedAt, @isApproved, @returnNote, @assignedTo, @managerNote, @housekeeperNote, @scheduledDate, @updatedAt)
            """,
            ("@id", request.Id),
            ("@name", request.Name),
            ("@address", request.Address),
            ("@isCompleted", request.IsCompleted),
            ("@priority", request.Priority),
            ("@completedAt", request.CompletedAt),
            ("@isApproved", request.IsApproved),
            ("@returnNote", request.ReturnNote),
            ("@assignedTo", request.AssignedTo),
            ("@managerNote", request.ManagerNote),
            ("@housekeeperNote", request.HousekeeperNote),
            ("@scheduledDate", request.ScheduledDate),
            ("@updatedAt", request.UpdatedAt ?? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
        return CreatedAtAction(nameof(GetById), new { id = request.Id }, new { id = request.Id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Request request)
    {
        if (!string.Equals(id, request.Id, StringComparison.Ordinal))
            return BadRequest("Primary keys in the body must match the route.");
        if (string.IsNullOrWhiteSpace(request.Id)) return BadRequest("id must not be empty.");
        if (request.ScheduledDate is not null && !DateOnly.TryParseExact(request.ScheduledDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            return BadRequest("scheduledDate must be yyyy-MM-dd.");
        var affected = await Execute("""
            UPDATE suites SET `name` = @name, `address` = @address, `isCompleted` = @isCompleted, `priority` = @priority, `completedAt` = @completedAt, `isApproved` = @isApproved, `returnNote` = @returnNote, `assignedTo` = @assignedTo, `managerNote` = @managerNote, `housekeeperNote` = @housekeeperNote, `scheduledDate` = @scheduledDate, `updatedAt` = @updatedAt
            WHERE `id` = @id
            """,
            ("@name", request.Name),
            ("@address", request.Address),
            ("@isCompleted", request.IsCompleted),
            ("@priority", request.Priority),
            ("@completedAt", request.CompletedAt),
            ("@isApproved", request.IsApproved),
            ("@returnNote", request.ReturnNote),
            ("@assignedTo", request.AssignedTo),
            ("@managerNote", request.ManagerNote),
            ("@housekeeperNote", request.HousekeeperNote),
            ("@scheduledDate", request.ScheduledDate),
            ("@updatedAt", request.UpdatedAt ?? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()),
            ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var affected = await Execute("DELETE FROM suites WHERE `id` = @id", ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }
}
