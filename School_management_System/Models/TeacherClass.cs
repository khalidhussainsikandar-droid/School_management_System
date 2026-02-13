using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Junction table: Assignment of a Teacher to a Class for a specific subject.
/// </summary>
public class TeacherClass
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Teacher")]
    public int TeacherId { get; set; }

    [Required]
    [Display(Name = "Class")]
    public int ClassId { get; set; }

    [StringLength(100)]
    [Display(Name = "Subject")]
    public string? Subject { get; set; }

    [Display(Name = "Is Primary")]
    public bool IsPrimary { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(TeacherId))]
    public virtual Teacher Teacher { get; set; } = null!;

    [ForeignKey(nameof(ClassId))]
    public virtual Class Class { get; set; } = null!;
}
