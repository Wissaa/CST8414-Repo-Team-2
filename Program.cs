using CST8414.Backend.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<DatabaseService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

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

app.Run();
