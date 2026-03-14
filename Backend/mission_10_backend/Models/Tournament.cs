using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace mission_10_backend.Models;

public partial class Tournament
{
    [Key]
    public int TourneyId { get; set; }

    public DateOnly? TourneyDate { get; set; }

    [MaxLength(50)]
    public string? TourneyLocation { get; set; }

    public virtual ICollection<TourneyMatch> TourneyMatches { get; set; } = new List<TourneyMatch>();
}