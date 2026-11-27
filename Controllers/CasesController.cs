using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/cases")]
public class CasesController(DatabaseService db) : DatabaseController(db)
{
    [HttpGet]
    public Task<IActionResult> GetAll(int? propertyId = null, int? suiteId = null, int? caseStatusId = null) =>
        Query("""
            SELECT id, name, casedescription AS caseDescription, casestatusid AS caseStatusId, casepriorityid AS casePriorityId, propertyid AS propertyId, suiteid AS suiteId FROM ServiceCase WHERE (@propertyId IS NULL OR propertyid = @propertyId) AND (@suiteId IS NULL OR suiteid = @suiteId) AND (@caseStatusId IS NULL OR casestatusid = @caseStatusId) ORDER BY id
            """, false, ("@propertyId", propertyId), ("@suiteId", suiteId), ("@caseStatusId", caseStatusId));

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT id, name, casedescription AS caseDescription, casestatusid AS caseStatusId, casepriorityid AS casePriorityId, propertyid AS propertyId, suiteid AS suiteId FROM ServiceCase WHERE id = @id
            """, true, ("@id", id));

}
