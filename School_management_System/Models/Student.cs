using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Represents a student in the school. Links to ApplicationUser when they have login access.
/// </summary>
public class Student
{
    public int Id { get; set; }

    [StringLength(450)]
    [Display(Name = "User Account")]
    public string? UserId { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Photo")]
    public string? PhotoPath { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(10)]
    public string? Gender { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(20)]
    [Phone]
    public string? Phone { get; set; }

    [StringLength(100)]
    [EmailAddress]
    public string? Email { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Created Date")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUser? User { get; set; }

    public virtual ICollection<StudentClass> StudentClasses { get; set; } = new List<StudentClass>();
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
    public virtual ICollection<Fee> Fees { get; set; } = new List<Fee>();
    public virtual ICollection<ParentStudent> ParentStudents { get; set; } = new List<ParentStudent>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [NotMapped]
    [Display(Name = "Full Name")]
    public string FullName => $"{FirstName} {LastName}";

    [NotMapped]
    [Display(Name = "Photo URL")]
    public string PhotoUrl => !string.IsNullOrEmpty(PhotoPath)
        ? $"/uploads/students/{PhotoPath}"
        : "/images/default-avatar.png";
}
