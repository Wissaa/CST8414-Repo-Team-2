using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/amenities")]
public class AmenitiesController(DatabaseService db) : DatabaseController(db)
{
    [HttpGet]
    public Task<IActionResult> GetAll() =>
        Query("""
            SELECT id, name, type, level, agroup, sortorder AS sortOrder FROM Amenity ORDER BY id
            """, false);

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT id, name, type, level, agroup, sortorder AS sortOrder FROM Amenity WHERE id = @id
            """, true, ("@id", id));

}
