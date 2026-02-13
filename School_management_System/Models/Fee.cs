using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Fee record assigned to a student. Supports partial payments.
/// Late fee is calculated when due date has passed.
/// </summary>
public class Fee
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    [Display(Name = "Amount")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Fee Type")]
    public string FeeType { get; set; } = "Tuition"; // Tuition, Transport, Lab, etc.

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    public DateTime DueDate { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Status")]
    public string Status { get; set; } = "Pending"; // Pending, Partial, Paid

    [Display(Name = "Late Fee Amount")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal LateFeeAmount { get; set; }

    [Display(Name = "Academic Year")]
    public int AcademicYear { get; set; } = DateTime.Now.Year;

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    [ForeignKey(nameof(StudentId))]
    public virtual Student Student { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    /// <summary>
    /// Total amount including late fee.
    /// </summary>
    [NotMapped]
    public decimal TotalAmount => Amount + LateFeeAmount;

    /// <summary>
    /// Sum of all payments made for this fee.
    /// </summary>
    [NotMapped]
    public decimal TotalPaid => Payments?.Sum(p => p.Amount) ?? 0;

    /// <summary>
    /// Remaining balance.
    /// </summary>
    [NotMapped]
    public decimal Balance => TotalAmount - TotalPaid;
}
