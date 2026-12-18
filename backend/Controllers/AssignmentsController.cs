using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/assignments")]
public class AssignmentsController(DatabaseService db) : DatabaseController(db)
{

    public record AssignmentRequest(
        int OwnerId,
        int UserId,
        bool Status,
        string Name,
        string ActivityStatus,
        DateTime DueDate,
        string Comments,
        int HousekeepingType,
        int SuiteId,
        int? ReservationId,
        int? HousekeeperId
    );

    [HttpGet]
    public Task<IActionResult> GetAll(int? housekeeperId = null, int? suiteId = null) =>
        Query("""
            SELECT a.id, a.ownerid AS ownerId, a.updatedid AS updatedId, a.updatedon AS updatedOn, a.status, a.name, a.activitystatus AS activityStatus, a.duedate AS dueDate, a.comments, h.housekeepingtype AS housekeepingType, h.suiteid AS suiteId, h.reservationid AS reservationId, h.housekeeperid AS housekeeperId FROM ActivityBase a JOIN ActivityHouseKeeping h ON h.activityid = a.id WHERE (@housekeeperId IS NULL OR h.housekeeperid = @housekeeperId) AND (@suiteId IS NULL OR h.suiteid = @suiteId) ORDER BY a.duedate
            """, false, ("@housekeeperId", housekeeperId), ("@suiteId", suiteId));

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT a.id, a.ownerid AS ownerId, a.updatedid AS updatedId, a.updatedon AS updatedOn, a.status, a.name, a.activitystatus AS activityStatus, a.duedate AS dueDate, a.comments, h.housekeepingtype AS housekeepingType, h.suiteid AS suiteId, h.reservationid AS reservationId, h.housekeeperid AS housekeeperId FROM ActivityBase a JOIN ActivityHouseKeeping h ON h.activityid = a.id WHERE a.id = @id
            """, true, ("@id", id));

    [HttpPost]
    public async Task<IActionResult> Create(AssignmentRequest assignment)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();
        await using var transaction =
            await connection.BeginTransactionAsync();

        var id = await Execute(connection, transaction, """
                                                        INSERT INTO ActivityBase
                                                            (ownerid, createdid, createdon, updatedid, updatedon, status, name, activitystatus, duedate, comments)
                                                        VALUES
                                                            (@ownerid, @userid, NOW(), @userid, NOW(), @active, @name, @status, @duedate, @comments)
                                                        """,
            ("@ownerid", assignment.OwnerId),
            ("@userid", assignment.UserId),
            ("@active", assignment.Status),
            ("@name", assignment.Name),
            ("@status", assignment.ActivityStatus),
            ("@duedate", assignment.DueDate),
            ("@comments", assignment.Comments));

        await Execute(connection, transaction, """
                                               INSERT INTO ActivityHouseKeeping
                                                   (activityid, housekeepingtype, suiteid,
                                                    reservationid, housekeeperid)
                                               VALUES
                                                   (@id, @type, @suiteid,
                                                    @reservationid, @housekeeperid)
                                               """,
            ("@id", id),
            ("@type", assignment.HousekeepingType),
            ("@suiteid", assignment.SuiteId),
            ("@reservationid", assignment.ReservationId),
            ("@housekeeperid", assignment.HousekeeperId));

        await transaction.CommitAsync();

        return CreatedAtAction(
            nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, AssignmentRequest assignment)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();
        await using var transaction =
            await connection.BeginTransactionAsync();

        await Execute(connection, transaction, """
                                               UPDATE ActivityBase a
                                               JOIN ActivityHouseKeeping h ON h.activityid = a.id
                                               SET a.updatedid = @userid, a.updatedon = NOW(), a.status = @active, a.name = @name,
                                                   a.activitystatus = @status,
                                                   a.duedate = @duedate,
                                                   a.comments = @comments,
                                                   h.housekeepingtype = @type,
                                                   h.suiteid = @suiteid,
                                                   h.reservationid = @reservationid,
                                                   h.housekeeperid = @housekeeperid
                                               WHERE a.id = @id
                                               """,
            ("@userid", assignment.UserId),
            ("@active", assignment.Status),
            ("@name", assignment.Name),
            ("@status", assignment.ActivityStatus),
            ("@duedate", assignment.DueDate),
            ("@comments", assignment.Comments),
            ("@type", assignment.HousekeepingType),
            ("@suiteid", assignment.SuiteId),
            ("@reservationid", assignment.ReservationId),
            ("@housekeeperid", assignment.HousekeeperId),
            ("@id", id));

        await transaction.CommitAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var connection = Db.GetConnection();
        await connection.OpenAsync();
        await using var transaction =
            await connection.BeginTransactionAsync();

        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
                              DELETE FROM ActivityHouseKeeping
                              WHERE activityid = @id
                              """;
        command.Parameters.AddWithValue("@id", id);

        if (await command.ExecuteNonQueryAsync() == 0)
            return NotFound();

        await Execute(connection, transaction, """
                                               DELETE FROM ActivityBase WHERE id = @id
                                               """, ("@id", id));

        await transaction.CommitAsync();

        return NoContent();
    }
}
