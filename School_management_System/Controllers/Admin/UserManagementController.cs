using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_management_System.Data;
using School_management_System.Models;
using School_management_System.ViewModels;

namespace School_management_System.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UserManagementController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public UserManagementController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
    }

    public async Task<IActionResult> Index(string? search, CancellationToken cancellationToken = default)
    {
        var users = _userManager.Users.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            users = users.Where(u =>
                (u.Email != null && u.Email.ToLower().Contains(term)) ||
                (u.UserName != null && u.UserName.ToLower().Contains(term)));
        }

        var viewModels = new List<UserRoleViewModel>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            viewModels.Add(new UserRoleViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? user.UserName ?? "",
                FullName = user.FullName,
                EmailConfirmed = user.EmailConfirmed,
                Roles = roles.ToList(),
                CreatedAt = user.CreatedAt,
                IsDefaultAdmin = user.Email == DbInitializer.DefaultAdminEmail
            });
        }

        ViewBag.Search = search;
        return View(viewModels.OrderBy(u => u.Email).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> CreateUser(CancellationToken cancellationToken = default)
    {
        ViewBag.Roles = await GetRoleListAsync();
        return View(new CreateUserViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(CreateUserViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,
                FullName = model.FullName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Role);
                TempData["Success"] = $"User '{model.Email}' created successfully with role '{model.Role}'.";
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
        }

        ViewBag.Roles = await GetRoleListAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditUserRole(string id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(Index));
        }

        var roles = await _userManager.GetRolesAsync(user);
        var model = new EditUserRoleViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? user.UserName ?? "",
            FullName = user.FullName,
            CurrentRoles = roles.ToList(),
            IsDefaultAdmin = user.Email == DbInitializer.DefaultAdminEmail
        };

        ViewBag.Roles = await GetRoleListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRole(string userId, string role, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(role))
        {
            TempData["Error"] = "Please select a role.";
            return RedirectToAction(nameof(EditUserRole), new { id = userId });
        }

        var userRoles = await _userManager.GetRolesAsync(user);
        if (userRoles.Contains(role))
        {
            TempData["Error"] = $"User already has the '{role}' role.";
            return RedirectToAction(nameof(EditUserRole), new { id = userId });
        }

        var result = await _userManager.AddToRoleAsync(user, role);
        if (result.Succeeded)
        {
            TempData["Success"] = $"Role '{role}' assigned to {user.Email}.";
        }
        else
        {
            TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(EditUserRole), new { id = userId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveRole(string userId, string role, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(Index));
        }

        // Prevent removing Admin role from default admin
        if (user.Email == DbInitializer.DefaultAdminEmail && role == DbInitializer.AdminRole)
        {
            TempData["Error"] = "Cannot remove Admin role from the main administrator account.";
            return RedirectToAction(nameof(EditUserRole), new { id = userId });
        }

        var result = await _userManager.RemoveFromRoleAsync(user, role);
        if (result.Succeeded)
        {
            TempData["Success"] = $"Role '{role}' removed from {user.Email}.";
        }
        else
        {
            TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(EditUserRole), new { id = userId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(Index));
        }

        if (user.Email == DbInitializer.DefaultAdminEmail)
        {
            TempData["Error"] = "Cannot delete the main administrator account.";
            return RedirectToAction(nameof(Index));
        }

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser != null && currentUser.Id == id)
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _userManager.DeleteAsync(user);
        if (result.Succeeded)
        {
            TempData["Success"] = $"User '{user.Email}' deleted successfully.";
        }
        else
        {
            TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<List<IdentityRole>> GetRoleListAsync()
    {
        return await _roleManager.Roles.OrderBy(r => r.Name!).ToListAsync();
    }
}
