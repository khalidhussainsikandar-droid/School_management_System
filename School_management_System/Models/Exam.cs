using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Represents an exam for a class (e.g., Mid-Term, Final, Quiz).
/// </summary>
public class Exam
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Class")]
    public int ClassId { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Exam Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Type")]
    public string Type { get; set; } = "MidTerm"; // MidTerm, Final, Quiz, Assignment

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Exam Date")]
    public DateTime ExamDate { get; set; }

    [Required]
    [Range(1, 1000)]
    [Display(Name = "Total Marks")]
    public int TotalMarks { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Grading Type")]
    public string GradingType { get; set; } = "Percentage"; // Percentage or GPA

    [StringLength(200)]
    [Display(Name = "Subject")]
    public string? Subject { get; set; }

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    [ForeignKey(nameof(ClassId))]
    public virtual Class Class { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
