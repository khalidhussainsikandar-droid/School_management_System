using System.ComponentModel.DataAnnotations;

namespace School_management_System.ViewModels;

public class StudentViewModel
{
    public int Id { get; set; }

    [Display(Name = "First Name")]
    [Required(ErrorMessage = "First name is required")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Display(Name = "Last Name")]
    [Required(ErrorMessage = "Last name is required")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Date of Birth")]
    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(10)]
    public string? Gender { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [Phone]
    [StringLength(20)]
    public string? Phone { get; set; }

    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }

    [Display(Name = "Photo")]
    public IFormFile? Photo { get; set; }

    public string? PhotoPath { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public int? ClassId { get; set; }
    public string? ClassName { get; set; }
}
