using Microsoft.AspNetCore.Identity;

namespace School_management_System.Models;

/// <summary>
/// Extended Identity User - base for all authenticated users in the system.
/// Add custom profile fields here that are common across roles.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Full display name (FirstName + LastName)
    /// </summary>
    public string? FullName { get; set; }

    /// <summary>
    /// When the user account was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Whether the user account is active (soft delete).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Last login timestamp for auditing.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
}
