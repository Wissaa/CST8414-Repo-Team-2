using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/properties")]
public class PropertiesController(IDatabaseService db) : DatabaseController(db)
{
    public record PropertyRequest(
        int OwnerId,
        int UserId,
        string Name,
        bool Status,
        int RegionId,
        int CityId,
        string Street,
        string PostalCode,
        decimal Latitude,
        decimal Longitude,
        string PropertyCode,
        bool Webpublished,
        bool Webindexed,
        string Weburl,
        int AssignedGsm,
        int AssignedHousekeeper,
        int PropertyManager,
        int AssignedGem,
        bool Has0bed,
        bool Has1bed,
        bool Has2bed,
        bool Has3bed,
        bool Has4bed,
        bool Has5bed,
        bool Has6bed,
        decimal Rate0bed,
        decimal Rate1bed,
        decimal Rate2bed,
        decimal Rate3bed,
        decimal Rate4bed,
        decimal Rate5bed,
        decimal Rate6bed,
        decimal Bathcount,
        int MinStayLength,
        bool Alliance,
        bool Contractrateexclude
    );

    [HttpGet]
    public Task<IActionResult> GetAll() =>
        Query("""
            SELECT id, name, street, postalcode AS postalCode, cityid AS cityId, regionid AS regionId, propertycode AS propertyCode , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `status` AS status, `glat` AS latitude, `glong` AS longitude, `webpublished` AS webpublished, `webindexed` AS webindexed, `weburl` AS weburl, `assignedgsm` AS assignedGsm, `assignedhousekeeper` AS assignedHousekeeper, `propertymanager` AS propertyManager, `assignedgem` AS assignedGem, `has0bed` AS has0bed, `has1bed` AS has1bed, `has2bed` AS has2bed, `has3bed` AS has3bed, `has4bed` AS has4bed, `has5bed` AS has5bed, `has6bed` AS has6bed, `rate0bed` AS rate0bed, `rate1bed` AS rate1bed, `rate2bed` AS rate2bed, `rate3bed` AS rate3bed, `rate4bed` AS rate4bed, `rate5bed` AS rate5bed, `rate6bed` AS rate6bed, `bathcount` AS bathcount, `minstaylength` AS minStayLength, `alliance` AS alliance, `contractrateexclude` AS contractrateexclude FROM Property ORDER BY id
            """, false);

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT id, name, street, postalcode AS postalCode, cityid AS cityId, regionid AS regionId, propertycode AS propertyCode , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `status` AS status, `glat` AS latitude, `glong` AS longitude, `webpublished` AS webpublished, `webindexed` AS webindexed, `weburl` AS weburl, `assignedgsm` AS assignedGsm, `assignedhousekeeper` AS assignedHousekeeper, `propertymanager` AS propertyManager, `assignedgem` AS assignedGem, `has0bed` AS has0bed, `has1bed` AS has1bed, `has2bed` AS has2bed, `has3bed` AS has3bed, `has4bed` AS has4bed, `has5bed` AS has5bed, `has6bed` AS has6bed, `rate0bed` AS rate0bed, `rate1bed` AS rate1bed, `rate2bed` AS rate2bed, `rate3bed` AS rate3bed, `rate4bed` AS rate4bed, `rate5bed` AS rate5bed, `rate6bed` AS rate6bed, `bathcount` AS bathcount, `minstaylength` AS minStayLength, `alliance` AS alliance, `contractrateexclude` AS contractrateexclude FROM Property WHERE id = @id
            """, true, ("@id", id));

    [HttpGet("{id:int}/suites")]
    public Task<IActionResult> GetSuites(int id) =>
        Query("""
            SELECT id, name, bedrooms, bathrooms, propertyid AS propertyId, statusid AS statusId FROM Suite WHERE propertyid = @id ORDER BY id
            """, false, ("@id", id));

    [HttpPost]
    public async Task<IActionResult> Create(PropertyRequest request)
    {
        var id = await Insert("""
            INSERT INTO Property (`ownerid`, `createdid`, `createdon`, `updatedid`, `updatedon`, `name`, `status`, `regionid`, `cityid`, `street`, `postalcode`, `glat`, `glong`, `propertycode`, `webpublished`, `webindexed`, `weburl`, `assignedgsm`, `assignedhousekeeper`, `propertymanager`, `assignedgem`, `has0bed`, `has1bed`, `has2bed`, `has3bed`, `has4bed`, `has5bed`, `has6bed`, `rate0bed`, `rate1bed`, `rate2bed`, `rate3bed`, `rate4bed`, `rate5bed`, `rate6bed`, `bathcount`, `minstaylength`, `alliance`, `contractrateexclude`)
            VALUES (@ownerid, @userid, CURRENT_TIMESTAMP, @userid, CURRENT_TIMESTAMP, @name, @status, @regionid, @cityid, @street, @postalcode, @glat, @glong, @propertycode, @webpublished, @webindexed, @weburl, @assignedgsm, @assignedhousekeeper, @propertymanager, @assignedgem, @has0bed, @has1bed, @has2bed, @has3bed, @has4bed, @has5bed, @has6bed, @rate0bed, @rate1bed, @rate2bed, @rate3bed, @rate4bed, @rate5bed, @rate6bed, @bathcount, @minstaylength, @alliance, @contractrateexclude)
            """,
            ("@ownerid", request.OwnerId),
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@status", request.Status),
            ("@regionid", request.RegionId),
            ("@cityid", request.CityId),
            ("@street", request.Street),
            ("@postalcode", request.PostalCode),
            ("@glat", request.Latitude),
            ("@glong", request.Longitude),
            ("@propertycode", request.PropertyCode),
            ("@webpublished", request.Webpublished),
            ("@webindexed", request.Webindexed),
            ("@weburl", request.Weburl),
            ("@assignedgsm", request.AssignedGsm),
            ("@assignedhousekeeper", request.AssignedHousekeeper),
            ("@propertymanager", request.PropertyManager),
            ("@assignedgem", request.AssignedGem),
            ("@has0bed", request.Has0bed),
            ("@has1bed", request.Has1bed),
            ("@has2bed", request.Has2bed),
            ("@has3bed", request.Has3bed),
            ("@has4bed", request.Has4bed),
            ("@has5bed", request.Has5bed),
            ("@has6bed", request.Has6bed),
            ("@rate0bed", request.Rate0bed),
            ("@rate1bed", request.Rate1bed),
            ("@rate2bed", request.Rate2bed),
            ("@rate3bed", request.Rate3bed),
            ("@rate4bed", request.Rate4bed),
            ("@rate5bed", request.Rate5bed),
            ("@rate6bed", request.Rate6bed),
            ("@bathcount", request.Bathcount),
            ("@minstaylength", request.MinStayLength),
            ("@alliance", request.Alliance),
            ("@contractrateexclude", request.Contractrateexclude));
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PropertyRequest request)
    {
        var affected = await Execute("""
            UPDATE Property SET `name` = @name, `status` = @status, `regionid` = @regionid, `cityid` = @cityid, `street` = @street, `postalcode` = @postalcode, `glat` = @glat, `glong` = @glong, `propertycode` = @propertycode, `webpublished` = @webpublished, `webindexed` = @webindexed, `weburl` = @weburl, `assignedgsm` = @assignedgsm, `assignedhousekeeper` = @assignedhousekeeper, `propertymanager` = @propertymanager, `assignedgem` = @assignedgem, `has0bed` = @has0bed, `has1bed` = @has1bed, `has2bed` = @has2bed, `has3bed` = @has3bed, `has4bed` = @has4bed, `has5bed` = @has5bed, `has6bed` = @has6bed, `rate0bed` = @rate0bed, `rate1bed` = @rate1bed, `rate2bed` = @rate2bed, `rate3bed` = @rate3bed, `rate4bed` = @rate4bed, `rate5bed` = @rate5bed, `rate6bed` = @rate6bed, `bathcount` = @bathcount, `minstaylength` = @minstaylength, `alliance` = @alliance, `contractrateexclude` = @contractrateexclude, `updatedid` = @userid, `updatedon` = CURRENT_TIMESTAMP WHERE id = @id
            """,
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@status", request.Status),
            ("@regionid", request.RegionId),
            ("@cityid", request.CityId),
            ("@street", request.Street),
            ("@postalcode", request.PostalCode),
            ("@glat", request.Latitude),
            ("@glong", request.Longitude),
            ("@propertycode", request.PropertyCode),
            ("@webpublished", request.Webpublished),
            ("@webindexed", request.Webindexed),
            ("@weburl", request.Weburl),
            ("@assignedgsm", request.AssignedGsm),
            ("@assignedhousekeeper", request.AssignedHousekeeper),
            ("@propertymanager", request.PropertyManager),
            ("@assignedgem", request.AssignedGem),
            ("@has0bed", request.Has0bed),
            ("@has1bed", request.Has1bed),
            ("@has2bed", request.Has2bed),
            ("@has3bed", request.Has3bed),
            ("@has4bed", request.Has4bed),
            ("@has5bed", request.Has5bed),
            ("@has6bed", request.Has6bed),
            ("@rate0bed", request.Rate0bed),
            ("@rate1bed", request.Rate1bed),
            ("@rate2bed", request.Rate2bed),
            ("@rate3bed", request.Rate3bed),
            ("@rate4bed", request.Rate4bed),
            ("@rate5bed", request.Rate5bed),
            ("@rate6bed", request.Rate6bed),
            ("@bathcount", request.Bathcount),
            ("@minstaylength", request.MinStayLength),
            ("@alliance", request.Alliance),
            ("@contractrateexclude", request.Contractrateexclude), ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var affected = await Execute("DELETE FROM Property WHERE id = @id", ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }
}
