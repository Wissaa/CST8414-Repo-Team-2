using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

// Suites from our "suites" table (same columns as the app's Room table)
[ApiController]
[Route("api/suites")]
public class SuitesController(DatabaseService db) : DatabaseController(db)
{
    // The columns we send back. The date is shown like the app does it (yyyy-MM-dd)
    private const string Columns = """
        id, name, address, isCompleted, priority, completedAt, isApproved,
        returnNote, assignedTo, managerNote, housekeeperNote,
        DATE_FORMAT(scheduledDate, '%Y-%m-%d') AS scheduledDate, updatedAt
        """;

    // GET api/suites : all suites
    [HttpGet]
    public Task<IActionResult> GetSuites() =>
        Query($"SELECT {Columns} FROM suites ORDER BY id");

    // GET api/suites/suite_1 : one suite
    [HttpGet("{id}")]
    public Task<IActionResult> GetById(string id) =>
        Query($"SELECT {Columns} FROM suites WHERE id = @id", true, ("@id", id));
}