using System.Security.Cryptography;
using System.Security.Claims;
using CST8414.Backend.Data;
using CST8414.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize(Roles = "Administrator,Leadership")]
public sealed class ConsoleDataController(
    IDatabaseService database,
    PasswordService passwords) : DatabaseController(database)
{
    private static readonly string[] Roles =
    [
        "Housekeeper", "Guest Service Manager", "Guest Experience Manager",
        "Operations Manager", "Leadership", "Administrator"
    ];

    public sealed record UserRequest(
        string Name, string Email, string Role, string Region,
        bool? Active, string? AccountStatus);

    public sealed record TemplateRequest(
        string Name, string Items, string? Status, int? Version);

    [HttpGet("suites")]
    public Task<IActionResult> GetSuites() => Query("""
        SELECT CAST(Id AS TEXT) AS id, Suite AS suite, Region AS region, City AS city,
               Building AS building, Owner AS owner, Team AS team, Type AS type,
               Status AS status, Priority AS priority, Due AS due, Completed AS completed,
               Grade AS grade, Version AS version, Reinspection AS reinspection,
               Archived AS archived, ConfirmedReady AS confirmedReady
        FROM ConsoleSuites ORDER BY Id
        """);

    [HttpGet("cases")]
    public Task<IActionResult> GetCases() => Query("""
        SELECT CAST(Id AS TEXT) AS id, CAST(SuiteId AS TEXT) AS suiteId,
               Category AS category, Severity AS severity, Owner AS owner,
               Status AS status, Created AS created, Description AS description,
               Blocking AS blocking
        FROM ConsoleCases ORDER BY Id DESC
        """);

    [HttpGet("inventory")]
    public Task<IActionResult> GetInventory() => Query("""
        SELECT CAST(Id AS TEXT) AS id, CAST(SuiteId AS TEXT) AS suiteId,
               Item AS item, Requested AS requested, Delivered AS delivered,
               Owner AS owner, Status AS status
        FROM ConsoleInventory ORDER BY Id DESC
        """);

    [Authorize(Roles = "Administrator")]
    [HttpGet("users")]
    public Task<IActionResult> GetUsers() => Query("""
        SELECT CAST(Id AS TEXT) AS id, FullName AS name, Email AS email,
               Role AS role, Region AS region, IsActive AS active,
               AccountStatus AS accountStatus, CreatedAt AS createdAt
        FROM AppUsers ORDER BY FullName COLLATE NOCASE
        """);

    [Authorize(Roles = "Administrator")]
    [HttpPost("users")]
    public async Task<IActionResult> CreateUser(UserRequest request)
    {
        var validation = ValidateUser(request);
        if (validation is not null) return BadRequest(new { message = validation });

        var temporaryRandomPassword = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var id = await Insert("""
            INSERT INTO AppUsers (FullName, Email, PasswordHash, Role, IsActive, Region, AccountStatus)
            VALUES (@name, @email, @hash, @role, 0, @region, 'Invitation pending')
            """,
            ("@name", request.Name.Trim()),
            ("@email", request.Email.Trim()),
            ("@hash", passwords.HashPassword(temporaryRandomPassword)),
            ("@role", request.Role),
            ("@region", request.Region));

        await AddAudit("Create", $"users/{id}", $"Created staff account for {request.Email}");
        var created = new
        {
            id = id.ToString(), name = request.Name.Trim(), email = request.Email.Trim(),
            role = request.Role, region = request.Region, active = false,
            accountStatus = "Invitation pending", invitationRequestedAt = DateTime.UtcNow
        };
        return Created($"/api/v1/users/{id}", created);
    }

    [Authorize(Roles = "Administrator")]
    [HttpPut("users/{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, UserRequest request)
    {
        var validation = ValidateUser(request);
        if (validation is not null) return BadRequest(new { message = validation });

        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var active = request.Active ?? true;
        var accountStatus = request.AccountStatus ?? (active ? "Active" : "Inactive");
        if (currentUserId == id.ToString() && (!active || request.Role != "Administrator"))
            return BadRequest(new { message = "You cannot disable your own account or remove your Administrator role." });

        var affected = await Execute("""
            UPDATE AppUsers
            SET FullName = @name, Email = @email, Role = @role, Region = @region,
                IsActive = @active, AccountStatus = @accountStatus
            WHERE Id = @id
            """,
            ("@name", request.Name.Trim()), ("@email", request.Email.Trim()),
            ("@role", request.Role), ("@region", request.Region),
            ("@active", active ? 1 : 0), ("@accountStatus", accountStatus), ("@id", id));
        if (affected == 0) return NotFound();

        await AddAudit("Update", $"users/{id}", $"Updated staff account for {request.Email}");
        return NoContent();
    }

    [Authorize(Roles = "Administrator")]
    [HttpGet("templates")]
    public Task<IActionResult> GetTemplates() => Query("""
        SELECT CAST(Id AS TEXT) AS id, Name AS name, Version AS version,
               Status AS status, Items AS items
        FROM ConsoleTemplates ORDER BY Name COLLATE NOCASE, Version DESC
        """);

    [Authorize(Roles = "Administrator")]
    [HttpPost("templates")]
    public async Task<IActionResult> CreateTemplate(TemplateRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Items))
            return BadRequest(new { message = "Template name and checklist items are required." });

        var version = Math.Max(1, request.Version ?? 1);
        var id = await Insert("""
            INSERT INTO ConsoleTemplates (Name, Version, Status, Items, CreatedAt, UpdatedAt)
            VALUES (@name, @version, 'Draft', @items, @now, @now)
            """,
            ("@name", request.Name.Trim()), ("@version", version),
            ("@items", request.Items), ("@now", DateTime.UtcNow.ToString("O")));
        await AddAudit("Create", $"templates/{id}", $"Created checklist template {request.Name}");
        return Created($"/api/v1/templates/{id}", new
        {
            id = id.ToString(), name = request.Name.Trim(), version,
            status = "Draft", items = request.Items
        });
    }

    [Authorize(Roles = "Administrator")]
    [HttpPut("templates/{id:int}")]
    public async Task<IActionResult> UpdateTemplate(int id, TemplateRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Items))
            return BadRequest(new { message = "Template name and checklist items are required." });

        var affected = await Execute("""
            UPDATE ConsoleTemplates
            SET Name = @name, Items = @items, Status = 'Draft',
                Version = @version, UpdatedAt = @now
            WHERE Id = @id AND Status <> 'Published'
            """,
            ("@name", request.Name.Trim()), ("@items", request.Items),
            ("@version", Math.Max(1, request.Version ?? 1)),
            ("@now", DateTime.UtcNow.ToString("O")), ("@id", id));
        if (affected == 0) return NotFound(new { message = "Template was not found or is published and cannot be edited." });

        await AddAudit("Update", $"templates/{id}", $"Updated checklist template {request.Name}");
        return NoContent();
    }

    [Authorize(Roles = "Administrator")]
    [HttpGet("audit-logs")]
    public Task<IActionResult> GetAuditLogs() => Query("""
        SELECT CAST(Id AS TEXT) AS id, Time AS time, Actor AS actor,
               Action AS action, Target AS target, Detail AS detail
        FROM ConsoleAudit ORDER BY Id DESC LIMIT 500
        """);

    [HttpGet("sync/status")]
    public Task<IActionResult> GetSyncStatus() => Query("""
        SELECT CAST(Id AS TEXT) AS id, CAST(SuiteId AS TEXT) AS suiteId,
               Status AS status, Message AS message
        FROM ConsoleSync ORDER BY Id DESC
        """);

    private string? ValidateUser(UserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return "Full name is required.";
        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@')) return "A valid email address is required.";
        if (!Roles.Contains(request.Role)) return "Select a valid staff role.";
        if (string.IsNullOrWhiteSpace(request.Region)) return "Region is required.";
        return null;
    }

    private async Task AddAudit(string action, string target, string detail)
    {
        var actor = User.FindFirst(ClaimTypes.Email)?.Value ?? User.Identity?.Name ?? "unknown";
        await Insert("""
            INSERT INTO ConsoleAudit (Time, Actor, Action, Target, Detail)
            VALUES (@time, @actor, @action, @target, @detail)
            """,
            ("@time", DateTime.UtcNow.ToString("O")), ("@actor", actor),
            ("@action", action), ("@target", target), ("@detail", detail));
    }
}
