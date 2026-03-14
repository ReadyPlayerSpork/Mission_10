using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace mission_10_backend.Models;

public partial class Bowler
{
    [Key]
    public int BowlerId { get; set; }

    [MaxLength(50)]
    public string? BowlerLastName { get; set; }

    [MaxLength(50)]
    public string? BowlerFirstName { get; set; }

    [MaxLength(1)]
    public string? BowlerMiddleInit { get; set; }

    [MaxLength(50)]
    public string? BowlerAddress { get; set; }

    [MaxLength(50)]
    public string? BowlerCity { get; set; }

    [MaxLength(2)]
    public string? BowlerState { get; set; }

    [MaxLength(10)]
    public string? BowlerZip { get; set; }

    [MaxLength(14)]
    public string? BowlerPhoneNumber { get; set; }

    public int? TeamId { get; set; }

    public virtual ICollection<BowlerScore> BowlerScores { get; set; } = new List<BowlerScore>();

    public virtual Team? Team { get; set; }
}