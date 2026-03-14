/*
 * ASP.NET CORE APPLICATION ENTRY POINT
 *
 * This file configures:
 * 1. CORS — which frontend origins are allowed to call this API (browser security).
 * 2. Controllers — API endpoints (e.g. /Bowlers) and JSON serialization.
 * 3. Database — Entity Framework Core + SQLite connection string from config.
 * 4. HTTP pipeline — HTTPS redirect, CORS, auth, and routing.
 *
 * DATA FLOW: Browser (React) → HTTP GET /Bowlers → this app → BowlersController → DbContext → SQLite.
 * CONFIGURATION: See appsettings.json and appsettings.Production.json for connection strings and CORS.
 */

using Microsoft.EntityFrameworkCore;
using mission_10_backend.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ========== CORS (Cross-Origin Resource Sharing) ==========
// When the React app runs on a different origin (e.g. http://localhost:5173) than the API (e.g. http://localhost:5023),
// the browser blocks requests unless the API sends the right CORS headers. Here we register policies:
// - "Configured": Used when Cors:Origins is set in config (e.g. in production). Only those origins are allowed.
// - "AllowAll": Used in development when Cors:Origins is not set; allows any origin (convenient but not for production).
// TO CUSTOMIZE: In appsettings.Production.json set "Cors": { "Origins": "https://your-frontend.com" } (semicolon-separated for multiple).
builder.Services.AddCors(options =>
{
    var originsValue = builder.Configuration["Cors:Origins"];
    var allowedOrigins = originsValue?.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? Array.Empty<string>();
    if (allowedOrigins.Length > 0)
    {
        options.AddPolicy("Configured", policy =>
        {
            policy.WithOrigins(allowedOrigins).AllowAnyMethod().AllowAnyHeader();
        });
    }
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

// ========== API Controllers and JSON ==========
// Registers all controllers (e.g. BowlersController). AddJsonOptions configures how .NET serializes
// C# objects to JSON: ReferenceHandler.IgnoreCycles avoids infinite loops when serializing entities with circular references (e.g. Bowler → Team → Bowlers). JSON property names are camelCase by default, which matches the frontend's BowlerDto.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddOpenApi();

// ========== DATABASE (Entity Framework Core + SQLite) ==========
// Registers BowlingDbContext so it can be injected into controllers. The connection string
// comes from configuration: appsettings.json has "ConnectionStrings:BowlingConnection".
// TO CUSTOMIZE: Change the connection string in appsettings.json (dev) or appsettings.Production.json (production).
// - SQLite: "Data Source=path/to/bowling_league.sqlite"
// - SQL Server: "Server=...;Database=...;User Id=...;Password=...;"
builder.Services.AddDbContext<BowlingDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("BowlingConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Apply the CORS policy: if Cors:Origins was set, use "Configured" (restrict to those origins); otherwise "AllowAll".
var corsOrigins = builder.Configuration["Cors:Origins"];
app.UseCors(!string.IsNullOrWhiteSpace(corsOrigins) ? "Configured" : "AllowAll");

app.UseAuthorization();

// Maps controller routes. [Route("[controller]")] on BowlersController → /Bowlers.
app.MapControllers();

app.Run();
