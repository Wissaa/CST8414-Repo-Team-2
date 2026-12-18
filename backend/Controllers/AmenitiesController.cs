using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/amenities")]
public class AmenitiesController(IDatabaseService db) : DatabaseController(db)
{
    public record AmenityRequest(
        int OwnerId,
        int UserId,
        string Name,
        bool Status,
        int Type,
        int Level,
        string Agroup,
        int SortOrder,
        string Icon,
        string FrName,
        bool Website,
        bool SellSheet,
        bool Email,
        bool Filterable,
        int EditOrder,
        bool Deprecated,
        string Options
    );

    [HttpGet]
    public Task<IActionResult> GetAll() =>
        Query("""
            SELECT id, name, type, level, agroup, sortorder AS sortOrder , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `status` AS status, `icon` AS icon, `frname` AS frName, `website` AS website, `sellsheet` AS sellSheet, `email` AS email, `filterable` AS filterable, `editorder` AS editOrder, `deprecated` AS deprecated, `options` AS options FROM Amenity ORDER BY id
            """, false);

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT id, name, type, level, agroup, sortorder AS sortOrder , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `status` AS status, `icon` AS icon, `frname` AS frName, `website` AS website, `sellsheet` AS sellSheet, `email` AS email, `filterable` AS filterable, `editorder` AS editOrder, `deprecated` AS deprecated, `options` AS options FROM Amenity WHERE id = @id
            """, true, ("@id", id));

    [HttpPost]
    public async Task<IActionResult> Create(AmenityRequest request)
    {
        var id = await Insert("""
            INSERT INTO Amenity (`ownerid`, `createdid`, `createdon`, `updatedid`, `updatedon`, `name`, `status`, `type`, `level`, `agroup`, `sortorder`, `icon`, `frname`, `website`, `sellsheet`, `email`, `filterable`, `editorder`, `deprecated`, `options`)
            VALUES (@ownerid, @userid, CURRENT_TIMESTAMP, @userid, CURRENT_TIMESTAMP, @name, @status, @type, @level, @agroup, @sortorder, @icon, @frname, @website, @sellsheet, @email, @filterable, @editorder, @deprecated, @options)
            """,
            ("@ownerid", request.OwnerId),
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@status", request.Status),
            ("@type", request.Type),
            ("@level", request.Level),
            ("@agroup", request.Agroup),
            ("@sortorder", request.SortOrder),
            ("@icon", request.Icon),
            ("@frname", request.FrName),
            ("@website", request.Website),
            ("@sellsheet", request.SellSheet),
            ("@email", request.Email),
            ("@filterable", request.Filterable),
            ("@editorder", request.EditOrder),
            ("@deprecated", request.Deprecated),
            ("@options", request.Options));
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AmenityRequest request)
    {
        var affected = await Execute("""
            UPDATE Amenity SET `name` = @name, `status` = @status, `type` = @type, `level` = @level, `agroup` = @agroup, `sortorder` = @sortorder, `icon` = @icon, `frname` = @frname, `website` = @website, `sellsheet` = @sellsheet, `email` = @email, `filterable` = @filterable, `editorder` = @editorder, `deprecated` = @deprecated, `options` = @options, `updatedid` = @userid, `updatedon` = CURRENT_TIMESTAMP WHERE id = @id
            """,
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@status", request.Status),
            ("@type", request.Type),
            ("@level", request.Level),
            ("@agroup", request.Agroup),
            ("@sortorder", request.SortOrder),
            ("@icon", request.Icon),
            ("@frname", request.FrName),
            ("@website", request.Website),
            ("@sellsheet", request.SellSheet),
            ("@email", request.Email),
            ("@filterable", request.Filterable),
            ("@editorder", request.EditOrder),
            ("@deprecated", request.Deprecated),
            ("@options", request.Options), ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var affected = await Execute("DELETE FROM Amenity WHERE id = @id", ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }
}
