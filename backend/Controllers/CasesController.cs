using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/cases")]
public class CasesController(IDatabaseService db) : DatabaseController(db)
{
    public record CaseRequest(
        int OwnerId,
        int UserId,
        string Name,
        bool Status,
        int RegionId,
        int Verifier,
        int CaseStatusId,
        int CasePriorityId,
        int SubjectId,
        string CaseDescription,
        bool Blocking,
        DateTime StartBlock,
        DateTime EndBlock,
        int PropertyId,
        int SuiteId,
        int CaseSourceId
    );

    [HttpGet]
    public Task<IActionResult> GetAll(int? propertyId = null, int? suiteId = null, int? caseStatusId = null) =>
        Query("""
            SELECT id, name, casedescription AS caseDescription, casestatusid AS caseStatusId, casepriorityid AS casePriorityId, propertyid AS propertyId, suiteid AS suiteId , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `status` AS status, `regionid` AS regionId, `verifier` AS verifier, `subjectid` AS subjectId, `blocking` AS blocking, `startblock` AS startBlock, `endblock` AS endBlock, `casesourceid` AS caseSourceId FROM ServiceCase WHERE (@propertyId IS NULL OR propertyid = @propertyId) AND (@suiteId IS NULL OR suiteid = @suiteId) AND (@caseStatusId IS NULL OR casestatusid = @caseStatusId) ORDER BY id
            """, false, ("@propertyId", propertyId), ("@suiteId", suiteId), ("@caseStatusId", caseStatusId));

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT id, name, casedescription AS caseDescription, casestatusid AS caseStatusId, casepriorityid AS casePriorityId, propertyid AS propertyId, suiteid AS suiteId , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `status` AS status, `regionid` AS regionId, `verifier` AS verifier, `subjectid` AS subjectId, `blocking` AS blocking, `startblock` AS startBlock, `endblock` AS endBlock, `casesourceid` AS caseSourceId FROM ServiceCase WHERE id = @id
            """, true, ("@id", id));

    [HttpPost]
    public async Task<IActionResult> Create(CaseRequest request)
    {
        var id = await Insert("""
            INSERT INTO ServiceCase (`ownerid`, `createdid`, `createdon`, `updatedid`, `updatedon`, `name`, `status`, `regionid`, `verifier`, `casestatusid`, `casepriorityid`, `subjectid`, `casedescription`, `blocking`, `startblock`, `endblock`, `propertyid`, `suiteid`, `casesourceid`)
            VALUES (@ownerid, @userid, CURRENT_TIMESTAMP, @userid, CURRENT_TIMESTAMP, @name, @status, @regionid, @verifier, @casestatusid, @casepriorityid, @subjectid, @casedescription, @blocking, @startblock, @endblock, @propertyid, @suiteid, @casesourceid)
            """,
            ("@ownerid", request.OwnerId),
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@status", request.Status),
            ("@regionid", request.RegionId),
            ("@verifier", request.Verifier),
            ("@casestatusid", request.CaseStatusId),
            ("@casepriorityid", request.CasePriorityId),
            ("@subjectid", request.SubjectId),
            ("@casedescription", request.CaseDescription),
            ("@blocking", request.Blocking),
            ("@startblock", request.StartBlock),
            ("@endblock", request.EndBlock),
            ("@propertyid", request.PropertyId),
            ("@suiteid", request.SuiteId),
            ("@casesourceid", request.CaseSourceId));
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CaseRequest request)
    {
        var affected = await Execute("""
            UPDATE ServiceCase SET `name` = @name, `status` = @status, `regionid` = @regionid, `verifier` = @verifier, `casestatusid` = @casestatusid, `casepriorityid` = @casepriorityid, `subjectid` = @subjectid, `casedescription` = @casedescription, `blocking` = @blocking, `startblock` = @startblock, `endblock` = @endblock, `propertyid` = @propertyid, `suiteid` = @suiteid, `casesourceid` = @casesourceid, `updatedid` = @userid, `updatedon` = CURRENT_TIMESTAMP WHERE id = @id
            """,
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@status", request.Status),
            ("@regionid", request.RegionId),
            ("@verifier", request.Verifier),
            ("@casestatusid", request.CaseStatusId),
            ("@casepriorityid", request.CasePriorityId),
            ("@subjectid", request.SubjectId),
            ("@casedescription", request.CaseDescription),
            ("@blocking", request.Blocking),
            ("@startblock", request.StartBlock),
            ("@endblock", request.EndBlock),
            ("@propertyid", request.PropertyId),
            ("@suiteid", request.SuiteId),
            ("@casesourceid", request.CaseSourceId), ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var affected = await Execute("DELETE FROM ServiceCase WHERE id = @id", ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }
}
