using CST8414.Backend.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddSingleton<SqliteDatabaseService>();

builder.Services.AddSingleton<IDatabaseService>(sp =>
    (builder.Configuration["DatabaseProvider"] ?? "MySQL") switch
    {
        "SQLite" => sp.GetRequiredService<SqliteDatabaseService>(),
        "MySQL" => sp.GetRequiredService<DatabaseService>(),
        _ => throw new InvalidOperationException(
            "Unknown DatabaseProvider")
    }
);

builder.Services.AddSingleton<DatabaseSyncService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// This is probably a better implementation, left in the code because it could be more secure for a final implementation

// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("Frontend", policy =>
//     {
//         policy.WithOrigins("http://localhost:5173")
//             .AllowAnyHeader()
//             .AllowAnyMethod();
//     });
// });

var app = builder.Build();

app.Services
    .GetRequiredService<SqliteDatabaseService>()
    .Initialize();

var syncMode = builder.Configuration["SyncMode"];

if (syncMode is not null)
{
    if (syncMode != "check" && syncMode != "apply")
        throw new InvalidOperationException("Invalid sync mode.");

    var sync = app.Services
        .GetRequiredService<DatabaseSyncService>();

    var result = await sync.RunAsync(
        apply: syncMode == "apply");

    Console.WriteLine(
        System.Text.Json.JsonSerializer.Serialize(
            result,
            new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            }));

    Environment.ExitCode =
        result.Conflicts.Count > 0 ? 2 : 0;

    return;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => "CST8414 Backend is online!");

app.MapGet("/api/health", async (DatabaseService db) =>
{
    try
    {
        await using var connection = db.GetConnection();
        await connection.OpenAsync();

        return Results.Ok(new
        {
            status = "OK",
            database = "Connected"
        });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Database connection failed");

        return Results.Problem(
            "Database connection failed.");
    }
});

app.MapGet("/api/health/sqlite", async (SqliteDatabaseService db) =>
{
    await using var connection = db.GetConnection();
    await connection.OpenAsync();

    await using var command = connection.CreateCommand();

    command.CommandText =
        "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table'";

    var count = await command.ExecuteScalarAsync();

    return Results.Ok(new
    {
        status = "OK",
        database = "SQLite",
        tables = count
    });
});

app.Run();