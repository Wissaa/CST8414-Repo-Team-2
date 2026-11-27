using Microsoft.AspNetCore.Mvc;
using CST8414.Backend.Data;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController(DatabaseService db) : DatabaseController(db)
{
    [HttpGet]
    public Task<IActionResult> GetAll(int? propertyId = null, int? suiteId = null) =>
        Query("""
            SELECT id, name, description, producttype AS productType, propertyid AS propertyId, suiteid AS suiteId FROM InventoryProduct WHERE (@propertyId IS NULL OR propertyid = @propertyId) AND (@suiteId IS NULL OR suiteid = @suiteId) ORDER BY id
            """, false, ("@propertyId", propertyId), ("@suiteId", suiteId));

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id) =>
        Query("""
            SELECT id, name, description, producttype AS productType, propertyid AS propertyId, suiteid AS suiteId FROM InventoryProduct WHERE id = @id
            """, true, ("@id", id));

}
