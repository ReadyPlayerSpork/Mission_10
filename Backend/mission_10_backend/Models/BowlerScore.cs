using System.ComponentModel.DataAnnotations;

namespace mission_10_backend.Models;

public partial class BowlerScore
{
    // Composite key: (MatchId, GameNumber, BowlerId) — configured via Fluent API in BowlingDbContext
    public int MatchId { get; set; }

    public short GameNumber { get; set; }

    public int BowlerId { get; set; }

    public short? RawScore { get; set; }

    public short? HandiCapScore { get; set; }

    public bool WonGame { get; set; }

    public virtual Bowler Bowler { get; set; } = null!;
}