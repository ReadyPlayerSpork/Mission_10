using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace mission_10_backend.Models;

public partial class Team
{
    [Key]
    public int TeamId { get; set; }

    [Required]
    [MaxLength(50)]
    public string TeamName { get; set; } = null!;

    public int? CaptainId { get; set; }

    public virtual ICollection<Bowler> Bowlers { get; set; } = new List<Bowler>();

    public virtual ICollection<TourneyMatch> TourneyMatchEvenLaneTeams { get; set; } = new List<TourneyMatch>();

    public virtual ICollection<TourneyMatch> TourneyMatchOddLaneTeams { get; set; } = new List<TourneyMatch>();
}