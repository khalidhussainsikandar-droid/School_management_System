using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Represents a parent/guardian. Linked to ApplicationUser for login and to Students via ParentStudent.
/// </summary>
public class Parent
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
    [EmailAddress]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(20)]
    [Phone]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }

    [StringLength(500)]
    [Display(Name = "Address")]
    public string? Address { get; set; }

    [Display(Name = "Created Date")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUser User { get; set; } = null!;

    public virtual ICollection<ParentStudent> ParentStudents { get; set; } = new List<ParentStudent>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [NotMapped]
    [Display(Name = "Full Name")]
    public string FullName => $"{FirstName} {LastName}";
}
