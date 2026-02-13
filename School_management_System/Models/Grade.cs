using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Grade record for a student in an exam.
/// Supports both Percentage and GPA grading.
/// </summary>
public class Grade
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    [Required]
    [Display(Name = "Exam")]
    public int ExamId { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    [Display(Name = "Marks Obtained")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal MarksObtained { get; set; }

    [StringLength(5)]
    [Display(Name = "Grade Letter")]
    public string? GradeLetter { get; set; } // A, B, C, D, F

    [Range(0, 4)]
    [Display(Name = "GPA")]
    [Column(TypeName = "decimal(3,2)")]
    public decimal? GPA { get; set; }

    [Display(Name = "Percentage")]
    [Column(TypeName = "decimal(5,2)")]
    public decimal? Percentage { get; set; }

    [StringLength(500)]
    [Display(Name = "Remarks")]
    public string? Remarks { get; set; }

    [Display(Name = "Entered At")]
    public DateTime EnteredAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    [ForeignKey(nameof(StudentId))]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey(nameof(ExamId))]
    public virtual Exam Exam { get; set; } = null!;
}
