using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

// Suites from our "suites" table (same columns as the app's Room table)
[ApiController]
[Route("api/suites")]
public class SuitesController(DatabaseService db) : DatabaseController(db)
{
    // What the app sends when it adds or changes a suite.
    // Notes can be empty, so they are "string?" (we save null as "")
    public record SuiteRequest(
        string Id,
        string Name,
        string Address,
        bool IsCompleted,
        string Priority,
        long? CompletedAt,
        bool IsApproved,
        string? ReturnNote,
        string? AssignedTo,
        string? ManagerNote,
        string? HousekeeperNote,
        string? ScheduledDate,
        long UpdatedAt
    );

    // The columns we send back. The date is shown like the app does it (yyyy-MM-dd)
    private const string Columns = """
        id, name, address, isCompleted, priority, completedAt, isApproved,
        returnNote, assignedTo, managerNote, housekeeperNote,
        DATE_FORMAT(scheduledDate, '%Y-%m-%d') AS scheduledDate, updatedAt
        """;

    // The values for the @names used in INSERT and UPDATE
    private static (string, object?)[] Params(string id, SuiteRequest s) =>
    [
        ("@id", id),
        ("@name", s.Name),
        ("@address", s.Address),
        ("@isCompleted", s.IsCompleted),
        ("@priority", s.Priority),
        ("@completedAt", s.CompletedAt),
        ("@isApproved", s.IsApproved),
        ("@returnNote", s.ReturnNote),
        ("@assignedTo", s.AssignedTo ?? ""),
        ("@managerNote", s.ManagerNote ?? ""),
        ("@housekeeperNote", s.HousekeeperNote ?? ""),
        ("@scheduledDate", string.IsNullOrEmpty(s.ScheduledDate) ? null : s.ScheduledDate),
        ("@updatedAt", s.UpdatedAt)
    ];

    // GET api/suites : all suites
    [HttpGet]
    public Task<IActionResult> GetSuites() =>
        Query($"SELECT {Columns} FROM suites ORDER BY id");

    // GET api/suites/suite_1 : one suite
    [HttpGet("{id}")]
    public Task<IActionResult> GetById(string id) =>
        Query($"SELECT {Columns} FROM suites WHERE id = @id", true, ("@id", id));

    // POST api/suites : add a new suite
    [HttpPost]
    public async Task<IActionResult> Create(SuiteRequest s)
    {
        try
        {
            await Execute("""
                INSERT INTO suites (id, name, address, isCompleted, priority, completedAt, isApproved,
                    returnNote, assignedTo, managerNote, housekeeperNote, scheduledDate, updatedAt)
                VALUES (@id, @name, @address, @isCompleted, @priority, @completedAt, @isApproved,
                    @returnNote, @assignedTo, @managerNote, @housekeeperNote, @scheduledDate, @updatedAt)
                """, Params(s.Id, s));
        }
        catch (MySqlConnector.MySqlException e) when (e.Number == 1062)
        {
            // 1062 = this id is already in the table
            return Conflict($"Suite {s.Id} already exists");
        }
        return CreatedAtAction(nameof(GetById), new { id = s.Id }, s);
    }

    // PUT api/suites/suite_1 : change a suite
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, SuiteRequest s)
    {
        if (s.Id != id) return BadRequest("The id in the URL and the body must match");

        var changed = await Execute("""
            UPDATE suites SET name = @name, address = @address, isCompleted = @isCompleted,
                priority = @priority, completedAt = @completedAt, isApproved = @isApproved,
                returnNote = @returnNote, assignedTo = @assignedTo, managerNote = @managerNote,
                housekeeperNote = @housekeeperNote, scheduledDate = @scheduledDate, updatedAt = @updatedAt
            WHERE id = @id
            """, Params(id, s));
        return changed == 0 ? NotFound() : NoContent();
    }

    // DELETE api/suites/suite_1 : remove a suite (its tasks, issues and inventory go too)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await Execute("DELETE FROM suites WHERE id = @id", ("@id", id));
        return deleted == 0 ? NotFound() : NoContent();
    }
}