using System.ComponentModel.DataAnnotations;

namespace School_management_System.Models;

/// <summary>
/// Represents a class/section in the school (e.g., Grade 10-A, Grade 9-B).
/// </summary>
public class Class
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Class Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(10)]
    [Display(Name = "Section")]
    public string Section { get; set; } = "A";

    [Required]
    [Display(Name = "Academic Year")]
    [Range(2020, 2030, ErrorMessage = "Academic year must be between 2020 and 2030")]
    public int AcademicYear { get; set; } = DateTime.Now.Year;

    [Range(1, 100)]
    [Display(Name = "Capacity")]
    public int Capacity { get; set; } = 40;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Created Date")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual ICollection<StudentClass> StudentClasses { get; set; } = new List<StudentClass>();
    public virtual ICollection<TeacherClass> TeacherClasses { get; set; } = new List<TeacherClass>();
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();

    /// <summary>
    /// Display name: e.g., "Grade 10-A (2025)"
    /// </summary>
    [Display(Name = "Display Name")]
    public string DisplayName => $"{Name}-{Section} ({AcademicYear})";
}
