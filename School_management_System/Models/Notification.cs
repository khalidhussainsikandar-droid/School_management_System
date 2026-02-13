using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Notification record - logs all sent notifications (email, SMS, etc.).
/// Used for absence alerts, fee reminders, and general notifications.
/// </summary>
public class Notification
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Type")]
    public string Type { get; set; } = "General"; // AbsenceAlert, FeeReminder, General

    [Required]
    [StringLength(200)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Message")]
    public string? Message { get; set; }

    [StringLength(450)]
    [Display(Name = "Recipient User Id")]
    public string? RecipientUserId { get; set; }

    [StringLength(255)]
    [Display(Name = "Recipient Email")]
    public string? RecipientEmail { get; set; }

    [StringLength(20)]
    [Display(Name = "Recipient Phone")]
    public string? RecipientPhone { get; set; }

    [Display(Name = "Student")]
    public int? StudentId { get; set; }

    [Display(Name = "Parent")]
    public int? ParentId { get; set; }

    [Required]
    [Display(Name = "Sent At")]
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Is Read")]
    public bool IsRead { get; set; }

    [StringLength(50)]
    [Display(Name = "Channel")]
    public string Channel { get; set; } = "Email"; // Email, SMS (future)

    [StringLength(50)]
    [Display(Name = "Status")]
    public string Status { get; set; } = "Sent"; // Sent, Failed, Pending

    [StringLength(500)]
    [Display(Name = "Error Message")]
    public string? ErrorMessage { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(StudentId))]
    public virtual Student? Student { get; set; }

    [ForeignKey(nameof(ParentId))]
    public virtual Parent? Parent { get; set; }
}
