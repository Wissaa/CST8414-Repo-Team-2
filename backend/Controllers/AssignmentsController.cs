using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/assignments")]
public class AssignmentsController(DatabaseService db) : DatabaseController(db)
{
    [HttpGet]
    public Task<IActionResult> GetAll(int? housekeeperId = null, int? suiteId = null) =>
        Query("""
            SELECT a.id, a.name, a.activitystatus AS activityStatus, a.duedate AS dueDate, a.comments, h.housekeepingtype AS housekeepingType, h.suiteid AS suiteId, h.reservationid AS reservationId, h.housekeeperid AS housekeeperId FROM ActivityBase a JOIN ActivityHouseKeeping h ON h.activityid = a.id WHERE (@housekeeperId IS NULL OR h.housekeeperid = @housekeeperId) AND (@suiteId IS NULL OR h.suiteid = @suiteId) ORDER BY a.duedate
            """, false, ("@housekeeperId", housekeeperId), ("@suiteId", suiteId));

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT a.id, a.name, a.activitystatus AS activityStatus, a.duedate AS dueDate, a.comments, h.housekeepingtype AS housekeepingType, h.suiteid AS suiteId, h.reservationid AS reservationId, h.housekeeperid AS housekeeperId FROM ActivityBase a JOIN ActivityHouseKeeping h ON h.activityid = a.id WHERE a.id = @id
            """, true, ("@id", id));

}
