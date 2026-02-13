using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_management_System.Data;

namespace School_management_System.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class FeesController : Controller
{
    private readonly ApplicationDbContext _context;

    public FeesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var fees = await _context.Fees
            .Include(f => f.Student)
            .Include(f => f.Payments)
            .OrderByDescending(f => f.CreatedAt)
            .Take(100)
            .ToListAsync(cancellationToken);
        return View(fees);
    }
}
