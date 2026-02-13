using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using School_management_System.Models;

namespace School_management_System.Data;

/// <summary>
/// Seeds the database with initial data: Roles and default Admin account.
/// Call this on application startup (only runs if data doesn't exist).
/// </summary>
public static class DbInitializer
{
    public const string AdminRole = "Admin";
    public const string TeacherRole = "Teacher";
    public const string StudentRole = "Student";
    public const string ParentRole = "Parent";

    public const string DefaultAdminEmail = "admin@school.com";
    public const string DefaultAdminPassword = "Admin@123"; // Change in production!

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            // Apply pending migrations
            await context.Database.MigrateAsync();

            // Seed Roles
            await SeedRolesAsync(roleManager, logger);

            // Seed Admin User
            await SeedAdminUserAsync(userManager, logger);

            // Optional: Seed sample data for development
            if (context.Classes.Count() == 0)
            {
                await SeedSampleDataAsync(context, logger);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, ILogger logger)
    {
        var roles = new[] { AdminRole, TeacherRole, StudentRole, ParentRole };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Created role: {Role}", role);
            }
        }
    }

    private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager, ILogger logger)
    {
        var adminUser = await userManager.FindByEmailAsync(DefaultAdminEmail);
        if (adminUser != null)
        {
            logger.LogInformation("Admin user already exists.");
            return;
        }

        adminUser = new ApplicationUser
        {
            UserName = DefaultAdminEmail,
            Email = DefaultAdminEmail,
            EmailConfirmed = true, // Skip email confirmation for default admin
            FullName = "System Administrator",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var result = await userManager.CreateAsync(adminUser, DefaultAdminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, AdminRole);
            logger.LogInformation("Default admin user created. Email: {Email}", DefaultAdminEmail);
        }
        else
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            logger.LogError("Failed to create admin user: {Errors}", errors);
            throw new InvalidOperationException($"Admin user creation failed: {errors}");
        }
    }

    /// <summary>
    /// Seeds sample classes for development/testing. Remove or disable in production.
    /// </summary>
    private static async Task SeedSampleDataAsync(ApplicationDbContext context, ILogger logger)
    {
        context.Classes.AddRange(
            new Class { Name = "Grade 10", Section = "A", AcademicYear = DateTime.Now.Year, Capacity = 40, IsActive = true },
            new Class { Name = "Grade 10", Section = "B", AcademicYear = DateTime.Now.Year, Capacity = 40, IsActive = true },
            new Class { Name = "Grade 9", Section = "A", AcademicYear = DateTime.Now.Year, Capacity = 40, IsActive = true }
        );
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded sample classes.");
    }
}
