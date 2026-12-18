using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController(IDatabaseService db) : DatabaseController(db)
{
    public record InventoryRequest(
        int OwnerId,
        int UserId,
        string Name,
        bool Status,
        decimal BasePrice,
        int QboItemId,
        int ProductType,
        int RegionId,
        int PropertyId,
        int SuiteId,
        DateTime StartDate,
        DateTime EndDate,
        bool Taxable,
        string Description,
        int CityId
    );

    [HttpGet]
    public Task<IActionResult> GetAll(int? propertyId = null, int? suiteId = null) =>
        Query("""
            SELECT id, name, description, producttype AS productType, propertyid AS propertyId, suiteid AS suiteId , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `status` AS status, `baseprice` AS basePrice, `qboitemid` AS qboItemId, `regionid` AS regionId, `startdate` AS startDate, `enddate` AS endDate, `taxable` AS taxable, `cityid` AS cityId FROM InventoryProduct WHERE (@propertyId IS NULL OR propertyid = @propertyId) AND (@suiteId IS NULL OR suiteid = @suiteId) ORDER BY id
            """, false, ("@propertyId", propertyId), ("@suiteId", suiteId));

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT id, name, description, producttype AS productType, propertyid AS propertyId, suiteid AS suiteId , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `status` AS status, `baseprice` AS basePrice, `qboitemid` AS qboItemId, `regionid` AS regionId, `startdate` AS startDate, `enddate` AS endDate, `taxable` AS taxable, `cityid` AS cityId FROM InventoryProduct WHERE id = @id
            """, true, ("@id", id));

    [HttpPost]
    public async Task<IActionResult> Create(InventoryRequest request)
    {
        var id = await Insert("""
            INSERT INTO InventoryProduct (`ownerid`, `createdid`, `createdon`, `updatedid`, `updatedon`, `name`, `status`, `baseprice`, `qboitemid`, `producttype`, `regionid`, `propertyid`, `suiteid`, `startdate`, `enddate`, `taxable`, `description`, `cityid`)
            VALUES (@ownerid, @userid, CURRENT_TIMESTAMP, @userid, CURRENT_TIMESTAMP, @name, @status, @baseprice, @qboitemid, @producttype, @regionid, @propertyid, @suiteid, @startdate, @enddate, @taxable, @description, @cityid)
            """,
            ("@ownerid", request.OwnerId),
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@status", request.Status),
            ("@baseprice", request.BasePrice),
            ("@qboitemid", request.QboItemId),
            ("@producttype", request.ProductType),
            ("@regionid", request.RegionId),
            ("@propertyid", request.PropertyId),
            ("@suiteid", request.SuiteId),
            ("@startdate", request.StartDate),
            ("@enddate", request.EndDate),
            ("@taxable", request.Taxable),
            ("@description", request.Description),
            ("@cityid", request.CityId));
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, InventoryRequest request)
    {
        var affected = await Execute("""
            UPDATE InventoryProduct SET `name` = @name, `status` = @status, `baseprice` = @baseprice, `qboitemid` = @qboitemid, `producttype` = @producttype, `regionid` = @regionid, `propertyid` = @propertyid, `suiteid` = @suiteid, `startdate` = @startdate, `enddate` = @enddate, `taxable` = @taxable, `description` = @description, `cityid` = @cityid, `updatedid` = @userid, `updatedon` = CURRENT_TIMESTAMP WHERE id = @id
            """,
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@status", request.Status),
            ("@baseprice", request.BasePrice),
            ("@qboitemid", request.QboItemId),
            ("@producttype", request.ProductType),
            ("@regionid", request.RegionId),
            ("@propertyid", request.PropertyId),
            ("@suiteid", request.SuiteId),
            ("@startdate", request.StartDate),
            ("@enddate", request.EndDate),
            ("@taxable", request.Taxable),
            ("@description", request.Description),
            ("@cityid", request.CityId), ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var affected = await Execute("DELETE FROM InventoryProduct WHERE id = @id", ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }
}
