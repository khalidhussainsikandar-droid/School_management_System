using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Junction table: Enrollment of a Student in a Class.
/// A student can be in one class per academic year.
/// </summary>
public class StudentClass
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    [Required]
    [Display(Name = "Class")]
    public int ClassId { get; set; }

    [Display(Name = "Enrolled Date")]
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    // Navigation Properties
    [ForeignKey(nameof(StudentId))]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey(nameof(ClassId))]
    public virtual Class Class { get; set; } = null!;
}
