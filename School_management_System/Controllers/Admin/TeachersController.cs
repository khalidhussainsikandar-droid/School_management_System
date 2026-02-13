using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_management_System.Data;

namespace School_management_System.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class TeachersController : Controller
{
    private readonly ApplicationDbContext _context;

    public TeachersController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var teachers = await _context.Teachers
            .Include(t => t.TeacherClasses)
            .ThenInclude(tc => tc.Class)
            .Where(t => t.IsActive)
            .ToListAsync(cancellationToken);
        return View(teachers);
    }
}
