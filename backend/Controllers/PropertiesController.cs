using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/properties")]
public class PropertiesController(DatabaseService db) : DatabaseController(db)
{
    [HttpGet]
    public Task<IActionResult> GetAll() =>
        Query("""
            SELECT id, name, street, postalcode AS postalCode, cityid AS cityId, regionid AS regionId, propertycode AS propertyCode FROM Property ORDER BY id
            """, false);

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT id, name, street, postalcode AS postalCode, cityid AS cityId, regionid AS regionId, propertycode AS propertyCode FROM Property WHERE id = @id
            """, true, ("@id", id));

    [HttpGet("{id:int}/suites")]
    public Task<IActionResult> GetSuites(int id) =>
        Query("""
            SELECT id, name, bedrooms, bathrooms, propertyid AS propertyId, statusid AS statusId FROM Suite WHERE propertyid = @id ORDER BY id
            """, false, ("@id", id));

}
