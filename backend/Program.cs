using CST8414.Backend.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddSingleton<SqliteDatabaseService>();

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

app.Run();
