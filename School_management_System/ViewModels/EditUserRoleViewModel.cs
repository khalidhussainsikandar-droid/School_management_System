using System.ComponentModel.DataAnnotations;

namespace School_management_System.ViewModels;

public class EditUserRoleViewModel
{
    public string UserId { get; set; } = string.Empty;

    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Full Name")]
    public string? FullName { get; set; }

    [Display(Name = "Current Roles")]
    public List<string> CurrentRoles { get; set; } = new();

    [Display(Name = "Assign Role")]
    public string? NewRole { get; set; }

    [Display(Name = "Remove Role")]
    public string? RoleToRemove { get; set; }

    public bool IsDefaultAdmin { get; set; }
}
