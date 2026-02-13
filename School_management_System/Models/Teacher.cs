using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Represents a teacher in the school. Always linked to an ApplicationUser for login.
/// </summary>
public class Teacher
{
    public int Id { get; set; }

    [Required]
    [StringLength(450)]
    [Display(Name = "User Account")]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Subject")]
    public string? Subject { get; set; }

    [StringLength(100)]
    [EmailAddress]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(20)]
    [Phone]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Created Date")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUser User { get; set; } = null!;

    public virtual ICollection<TeacherClass> TeacherClasses { get; set; } = new List<TeacherClass>();
    public virtual ICollection<Attendance> AttendancesMarked { get; set; } = new List<Attendance>();
    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();

    [NotMapped]
    [Display(Name = "Full Name")]
    public string FullName => $"{FirstName} {LastName}";
}
