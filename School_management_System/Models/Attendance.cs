using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Daily attendance record for a student in a class.
/// One record per student per class per date.
/// </summary>
public class Attendance
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    [Required]
    [Display(Name = "Class")]
    public int ClassId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime AttendanceDate { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Status")]
    public string Status { get; set; } = "Present"; // Present, Absent, Late, Excused

    [Display(Name = "Marked By")]
    public int? MarkedByTeacherId { get; set; }

    [StringLength(500)]
    [Display(Name = "Remarks")]
    public string? Remarks { get; set; }

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    [ForeignKey(nameof(StudentId))]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey(nameof(ClassId))]
    public virtual Class Class { get; set; } = null!;

    [ForeignKey(nameof(MarkedByTeacherId))]
    public virtual Teacher? MarkedByTeacher { get; set; }
}
