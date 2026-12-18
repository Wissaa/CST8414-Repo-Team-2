using System.Security.Claims;
using System.Text;
using CST8414.Backend.Data;
using CST8414.Backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddSingleton<SqliteDatabaseService>();
builder.Services.AddSingleton<IDatabaseService>(services =>
{
    var provider = builder.Configuration["DatabaseProvider"];
    return provider?.ToLowerInvariant() switch
    {
        "sqlite" => services.GetRequiredService<SqliteDatabaseService>(),
        _ => services.GetRequiredService<DatabaseService>()
    };
});

builder.Services.AddSingleton<PasswordService>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddSingleton<ConsoleBootstrapper>();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key must be configured.");
if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("Jwt:Key must be at least 32 bytes long.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "CST8414.SuiteFlow";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "CST8414.SuiteFlow.Web";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .WithOrigins("http://localhost:5173")
        .AllowAnyMethod()
        .AllowAnyHeader());
});

var app = builder.Build();

app.Services.GetRequiredService<SqliteDatabaseService>().Initialize();
if (app.Environment.IsDevelopment())
    await app.Services.GetRequiredService<ConsoleBootstrapper>().SeedDevelopmentAccountsAsync();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => "CST8414 Backend is online!");
app.MapGet("/api/health/sqlite", async (SqliteDatabaseService db) =>
{
    await using var connection = db.GetConnection();
    await connection.OpenAsync();
    await using var command = connection.CreateCommand();
    command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table'";
    var count = await command.ExecuteScalarAsync();
    return Results.Ok(new { status = "OK", database = "SQLite", tables = count });
});
app.MapGet("/api/v1/health", () => Results.Ok(new
{
    status = "OK",
    service = "SuiteFlow API",
    database = "SQLite"
}));

app.Run();
