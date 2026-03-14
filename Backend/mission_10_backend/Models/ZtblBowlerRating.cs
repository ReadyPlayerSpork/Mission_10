using System.ComponentModel.DataAnnotations;

namespace mission_10_backend.Models;

public partial class ZtblBowlerRating
{
    [Key]
    [Required]
    [MaxLength(15)]
    public string BowlerRating { get; set; } = null!;

    public short? BowlerLowAvg { get; set; }

    public short? BowlerHighAvg { get; set; }
}