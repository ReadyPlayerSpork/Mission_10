using System.ComponentModel.DataAnnotations;

namespace mission_10_backend.Models;

public partial class ZtblSkipLabel
{
    [Key]
    public int LabelCount { get; set; }
}