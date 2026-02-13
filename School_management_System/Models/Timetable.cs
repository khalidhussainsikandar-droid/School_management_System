using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Timetable entry - schedule of subjects for a class.
/// </summary>
public class Timetable
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Class")]
    public int ClassId { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Day of Week")]
    public string DayOfWeek { get; set; } = string.Empty; // Monday, Tuesday, etc.

    [Required]
    [StringLength(20)]
    [Display(Name = "Period")]
    public string Period { get; set; } = string.Empty; // Period 1, Period 2, etc.

    [Required]
    [StringLength(100)]
    [Display(Name = "Subject")]
    public string Subject { get; set; } = string.Empty;

    [Display(Name = "Teacher")]
    public int? TeacherId { get; set; }

    [StringLength(20)]
    [Display(Name = "Start Time")]
    public string StartTime { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "End Time")]
    public string EndTime { get; set; } = string.Empty;

    [Display(Name = "Room")]
    [StringLength(50)]
    public string? Room { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(ClassId))]
    public virtual Class Class { get; set; } = null!;

    [ForeignKey(nameof(TeacherId))]
    public virtual Teacher? Teacher { get; set; }
}
