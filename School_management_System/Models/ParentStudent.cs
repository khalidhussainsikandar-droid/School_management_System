using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Junction table: Links a Parent to their Child (Student).
/// A parent can have multiple children; a student can have multiple parents.
/// </summary>
public class ParentStudent
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Parent")]
    public int ParentId { get; set; }

    [Required]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    [StringLength(50)]
    [Display(Name = "Relationship")]
    public string Relationship { get; set; } = "Parent"; // Father, Mother, Guardian

    [Display(Name = "Is Primary")]
    public bool IsPrimary { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(ParentId))]
    public virtual Parent Parent { get; set; } = null!;

    [ForeignKey(nameof(StudentId))]
    public virtual Student Student { get; set; } = null!;
}
