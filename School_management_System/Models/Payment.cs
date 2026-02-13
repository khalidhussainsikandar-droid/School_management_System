using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_management_System.Models;

/// <summary>
/// Payment record for a fee. Supports partial payments.
/// </summary>
public class Payment
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Fee")]
    public int FeeId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    [Display(Name = "Amount")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Payment Date")]
    public DateTime PaymentDate { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = "Cash"; // Cash, Card, Online, Cheque

    [Required]
    [StringLength(50)]
    [Display(Name = "Receipt Number")]
    public string ReceiptNumber { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Transaction Reference")]
    public string? TransactionRef { get; set; }

    [StringLength(500)]
    [Display(Name = "Remarks")]
    public string? Remarks { get; set; }

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(450)]
    [Display(Name = "Received By")]
    public string? ReceivedByUserId { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(FeeId))]
    public virtual Fee Fee { get; set; } = null!;
}
