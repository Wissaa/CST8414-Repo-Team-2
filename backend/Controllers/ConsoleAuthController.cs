using System.Data.Common;
using System.Security.Claims;
using CST8414.Backend.Data;
using CST8414.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CST8414.Backend.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class ConsoleAuthController(
    IDatabaseService database,
    PasswordService passwords,
    JwtTokenService tokens) : ControllerBase
{
    public sealed record LoginRequest(string Email, string Password);
    public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
    public sealed record InviteRequest(string UserId);

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
            return BadRequest(new { message = "Enter your email and password." });

        await using var connection = database.GetConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, FullName, Email, PasswordHash, Role, Region, IsActive, AccountStatus
            FROM AppUsers WHERE Email = @email COLLATE NOCASE LIMIT 1
            """;
        Add(command, "@email", request.Email.Trim());

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return Unauthorized(new { message = "Invalid email or password." });

        var id = Convert.ToInt32(reader["Id"]);
        var name = Convert.ToString(reader["FullName"]) ?? "";
        var email = Convert.ToString(reader["Email"]) ?? "";
        var passwordHash = Convert.ToString(reader["PasswordHash"]) ?? "";
        var role = Convert.ToString(reader["Role"]) ?? "";
        var region = Convert.ToString(reader["Region"]) ?? "All";
        var active = Convert.ToInt32(reader["IsActive"]) == 1;
        var accountStatus = Convert.ToString(reader["AccountStatus"]) ?? (active ? "Active" : "Inactive");
        await reader.CloseAsync();

        if (!active || accountStatus != "Active" || role is not ("Administrator" or "Leadership") ||
            !passwords.VerifyPassword(request.Password, passwordHash))
            return Unauthorized(new { message = "Invalid email or password, or this account cannot access the console." });

        var accessToken = tokens.Create(id, email, role);
        return Ok(new
        {
            accessToken,
            user = new
            {
                id = id.ToString(), name, email, role, region,
                active = true, accountStatus
            }
        });
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost("invite")]
    public IActionResult Invite(InviteRequest request) =>
        Accepted(new { message = "The account is marked as invitation pending. Email delivery is not configured in this local project." });

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 12)
            return BadRequest(new { message = "The new password must contain at least 12 characters." });

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userId, out var id)) return Unauthorized();

        await using var connection = database.GetConnection();
        await connection.OpenAsync();
        await using var read = connection.CreateCommand();
        read.CommandText = "SELECT PasswordHash FROM AppUsers WHERE Id = @id";
        Add(read, "@id", id);
        var stored = Convert.ToString(await read.ExecuteScalarAsync());
        if (stored is null || !passwords.VerifyPassword(request.CurrentPassword, stored))
            return BadRequest(new { message = "Current password is incorrect." });

        await using var update = connection.CreateCommand();
        update.CommandText = "UPDATE AppUsers SET PasswordHash = @hash WHERE Id = @id";
        Add(update, "@hash", passwords.HashPassword(request.NewPassword));
        Add(update, "@id", id);
        await update.ExecuteNonQueryAsync();
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public IActionResult ForgotPassword() =>
        StatusCode(StatusCodes.Status501NotImplemented,
            new { message = "Password recovery email is not configured for this local backend." });

    private static void Add(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
