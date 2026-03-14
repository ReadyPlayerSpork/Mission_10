using System;
using System.ComponentModel.DataAnnotations;

namespace mission_10_backend.Models;

public partial class ZtblWeek
{
    [Key]
    public DateOnly WeekStart { get; set; }

    public DateOnly? WeekEnd { get; set; }
}