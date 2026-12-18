using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/assignments")]
public class AssignmentsController(IDatabaseService db) : DatabaseController(db)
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

        var id = await Insert(connection, transaction, """
                                                        INSERT INTO ActivityBase
                                                            (ownerid, createdid, createdon, updatedid, updatedon, status, name, activitystatus, duedate, comments)
                                                        VALUES
                                                            (@ownerid, @userid, CURRENT_TIMESTAMP, @userid, CURRENT_TIMESTAMP, @active, @name, @status, @duedate, @comments)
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

        // SQLite cannot update two joined tables in one UPDATE.
        // Keep both writes in the same transaction on either provider.
        var affected = await Execute(connection, transaction, """
            UPDATE ActivityBase
            SET updatedid = @userid, updatedon = CURRENT_TIMESTAMP,
                status = @active, name = @name, activitystatus = @status,
                duedate = @duedate, comments = @comments
            WHERE id = @id
            """,
            ("@userid", assignment.UserId),
            ("@active", assignment.Status),
            ("@name", assignment.Name),
            ("@status", assignment.ActivityStatus),
            ("@duedate", assignment.DueDate),
            ("@comments", assignment.Comments),
            ("@id", id));

        var childAffected = await Execute(connection, transaction, """
            UPDATE ActivityHouseKeeping
            SET housekeepingtype = @type, suiteid = @suiteid,
                reservationid = @reservationid, housekeeperid = @housekeeperid
            WHERE activityid = @id
            """,
            ("@type", assignment.HousekeepingType),
            ("@suiteid", assignment.SuiteId),
            ("@reservationid", assignment.ReservationId),
            ("@housekeeperid", assignment.HousekeeperId),
            ("@id", id));

        // Some provider configurations report zero for an unchanged row.
        // Distinguish that from a missing assignment before committing.
        if (affected == 0 || childAffected == 0)
        {
            await using var check = connection.CreateCommand();
            check.Transaction = transaction;
            check.CommandText = """
                SELECT COUNT(*) FROM ActivityBase a
                JOIN ActivityHouseKeeping h ON h.activityid = a.id
                WHERE a.id = @id
                """;
            AddParameters(check, ("@id", id));
            if (Convert.ToInt64(await check.ExecuteScalarAsync()) == 0)
            {
                await transaction.RollbackAsync();
                return NotFound();
            }
        }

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
        AddParameters(command, ("@id", id));

        if (await command.ExecuteNonQueryAsync() == 0)
            return NotFound();

        await Execute(connection, transaction, """
                                               DELETE FROM ActivityBase WHERE id = @id
                                               """, ("@id", id));

        await transaction.CommitAsync();

        return NoContent();
    }
}
