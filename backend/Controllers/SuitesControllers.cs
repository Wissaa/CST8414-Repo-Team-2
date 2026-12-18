using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/suites")]
public class SuitesController(IDatabaseService db)
    : DatabaseController(db)
{
    public record SuiteRequest(
        int OwnerId,
        int UserId,
        string Name,
        decimal Bedrooms,
        decimal Bathrooms,
        int Sqft,
        int SuperintendentId,
        string Phone,
        string Wifi,
        string AccessCode,
        string Mailbox,
        string ParkingNotes,
        string StorageNotes,
        bool GuestRegistration,
        string GuestLink,
        string Code,
        bool Status,
        int StatusId,
        string AccountingNotes,
        bool Alliance
    );

    [HttpGet]
    public Task<IActionResult> GetSuites() =>
        Query("""
              SELECT id, name, bedrooms, bathrooms,
                     propertyid AS propertyId,
                     statusid AS statusId , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `sqft` AS sqft, `superintendentid` AS superintendentId, `phone` AS phone, `wifi` AS wifi, `accesscode` AS accessCode, `mailbox` AS mailbox, `parkingnotes` AS parkingNotes, `storagenotes` AS storageNotes, `guestregistration` AS guestRegistration, `guestlink` AS guestLink, `code` AS code, `status` AS status, `accountingnotes` AS accountingNotes, `alliance` AS alliance FROM Suite
              """);

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
              SELECT id, name, bedrooms, bathrooms,
                     propertyid AS propertyId,
                     statusid AS statusId , `ownerid` AS ownerId, `createdid` AS createdId, `createdon` AS createdOn, `updatedid` AS updatedId, `updatedon` AS updatedOn, `sqft` AS sqft, `superintendentid` AS superintendentId, `phone` AS phone, `wifi` AS wifi, `accesscode` AS accessCode, `mailbox` AS mailbox, `parkingnotes` AS parkingNotes, `storagenotes` AS storageNotes, `guestregistration` AS guestRegistration, `guestlink` AS guestLink, `code` AS code, `status` AS status, `accountingnotes` AS accountingNotes, `alliance` AS alliance FROM Suite WHERE id = @id
              """, true, ("@id", id));

    [HttpPost]
    public async Task<IActionResult> Create(SuiteRequest request)
    {
        var id = await Insert("""
            INSERT INTO Suite (`ownerid`, `createdid`, `createdon`, `updatedid`, `updatedon`, `name`, `bedrooms`, `bathrooms`, `sqft`, `superintendentid`, `phone`, `wifi`, `accesscode`, `mailbox`, `parkingnotes`, `storagenotes`, `guestregistration`, `guestlink`, `code`, `status`, `statusid`, `accountingnotes`, `alliance`)
            VALUES (@ownerid, @userid, CURRENT_TIMESTAMP, @userid, CURRENT_TIMESTAMP, @name, @bedrooms, @bathrooms, @sqft, @superintendentid, @phone, @wifi, @accesscode, @mailbox, @parkingnotes, @storagenotes, @guestregistration, @guestlink, @code, @status, @statusid, @accountingnotes, @alliance)
            """,
            ("@ownerid", request.OwnerId),
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@bedrooms", request.Bedrooms),
            ("@bathrooms", request.Bathrooms),
            ("@sqft", request.Sqft),
            ("@superintendentid", request.SuperintendentId),
            ("@phone", request.Phone),
            ("@wifi", request.Wifi),
            ("@accesscode", request.AccessCode),
            ("@mailbox", request.Mailbox),
            ("@parkingnotes", request.ParkingNotes),
            ("@storagenotes", request.StorageNotes),
            ("@guestregistration", request.GuestRegistration),
            ("@guestlink", request.GuestLink),
            ("@code", request.Code),
            ("@status", request.Status),
            ("@statusid", request.StatusId),
            ("@accountingnotes", request.AccountingNotes),
            ("@alliance", request.Alliance));
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SuiteRequest request)
    {
        var affected = await Execute("""
            UPDATE Suite SET `name` = @name, `bedrooms` = @bedrooms, `bathrooms` = @bathrooms, `sqft` = @sqft, `superintendentid` = @superintendentid, `phone` = @phone, `wifi` = @wifi, `accesscode` = @accesscode, `mailbox` = @mailbox, `parkingnotes` = @parkingnotes, `storagenotes` = @storagenotes, `guestregistration` = @guestregistration, `guestlink` = @guestlink, `code` = @code, `status` = @status, `statusid` = @statusid, `accountingnotes` = @accountingnotes, `alliance` = @alliance, `updatedid` = @userid, `updatedon` = CURRENT_TIMESTAMP WHERE id = @id
            """,
            ("@userid", request.UserId),
            ("@name", request.Name),
            ("@bedrooms", request.Bedrooms),
            ("@bathrooms", request.Bathrooms),
            ("@sqft", request.Sqft),
            ("@superintendentid", request.SuperintendentId),
            ("@phone", request.Phone),
            ("@wifi", request.Wifi),
            ("@accesscode", request.AccessCode),
            ("@mailbox", request.Mailbox),
            ("@parkingnotes", request.ParkingNotes),
            ("@storagenotes", request.StorageNotes),
            ("@guestregistration", request.GuestRegistration),
            ("@guestlink", request.GuestLink),
            ("@code", request.Code),
            ("@status", request.Status),
            ("@statusid", request.StatusId),
            ("@accountingnotes", request.AccountingNotes),
            ("@alliance", request.Alliance), ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var affected = await Execute("DELETE FROM Suite WHERE id = @id", ("@id", id));
        return affected == 0 ? NotFound() : NoContent();
    }
}
