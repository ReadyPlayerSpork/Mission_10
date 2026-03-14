namespace mission_10_backend.Models;

public partial class MatchGame
{
    // Composite key: (MatchId, GameNumber) — configured via Fluent API in BowlingDbContext
    public int MatchId { get; set; }

    public short GameNumber { get; set; }

    public int? WinningTeamId { get; set; }

    public virtual TourneyMatch Match { get; set; } = null!;
}