/*
 * BOWLERS API CONTROLLER — Backend endpoint that the frontend calls
 *
 * This controller exposes one endpoint: GET /Bowlers (route comes from [Route("[controller]")] → "Bowlers").
 *
 * REQUEST: The React app sends a simple GET request to {apiBaseUrl}/Bowlers (no query or body).
 *
 * RESPONSE: JSON array of objects with: BowlerFirstName, BowlerMiddleInit, BowlerLastName, TeamName,
 * BowlerAddress, BowlerCity, BowlerState, BowlerZip, BowlerPhoneNumber. ASP.NET serializes these in camelCase
 * (e.g. bowlerFirstName) so the frontend's api/bowlers.ts can map them to its Bowler type.
 *
 * DATABASE FLOW: The action uses BowlingDbContext (injected) to query the Bowlers table, include the related
 * Team, filter to Marlins and Sharks, and project to an anonymous type (no sensitive or extra fields).
 */

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mission_10_backend.Data;

namespace mission_10_backend.Controllers;

[ApiController]
[Route("[controller]")]  // Route prefix: "Bowlers" → base URL is /Bowlers (e.g. https://localhost:5023/Bowlers).
public class BowlersController : ControllerBase
{
    private readonly BowlingDbContext _context;

    // Dependency injection: the framework creates BowlingDbContext (using the connection string from config) and passes it here.
    public BowlersController(BowlingDbContext context)
    {
        _context = context;
    }

    [HttpGet]  // Responds to GET /Bowlers (no additional path).
    public async Task<IActionResult> GetBowlers()
    {
        // Query the database: Bowlers table, join Team, filter to Marlins or Sharks, select only the fields we want to expose to the frontend.
        var bowlers = await _context.Bowlers
            .Include(b => b.Team)  // Load the related Team so we can use b.Team.TeamName.
            .Where(b => b.Team != null && (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
            .Select(b => new
            {
                b.BowlerFirstName,
                b.BowlerMiddleInit,
                b.BowlerLastName,
                b.Team!.TeamName,
                b.BowlerAddress,
                b.BowlerCity,
                b.BowlerState,
                b.BowlerZip,
                b.BowlerPhoneNumber
            })
            .ToListAsync();

        // Return 200 OK with the list. ASP.NET serializes the anonymous type to JSON (camelCase by default).
        return Ok(bowlers);
    }
}
