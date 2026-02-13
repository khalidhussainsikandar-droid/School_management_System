using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_management_System.Data;

namespace School_management_System.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var totalStudents = await _context.Students.CountAsync(s => s.IsActive, cancellationToken);
        var totalTeachers = await _context.Teachers.CountAsync(t => t.IsActive, cancellationToken);
        var totalClasses = await _context.Classes.CountAsync(c => c.IsActive, cancellationToken);

        var fees = await _context.Fees
            .Include(f => f.Payments)
            .ToListAsync(cancellationToken);

        var totalFeeAmount = fees.Sum(f => f.Amount + f.LateFeeAmount);
        var totalPaid = fees.Sum(f => f.Payments?.Sum(p => p.Amount) ?? 0);
        var totalPending = totalFeeAmount - totalPaid;

        var today = DateTime.Today;
        var attendanceToday = await _context.Attendances
            .CountAsync(a => a.AttendanceDate == today && a.Status == "Present", cancellationToken);
        var absentToday = await _context.Attendances
            .CountAsync(a => a.AttendanceDate == today && a.Status == "Absent", cancellationToken);

        ViewBag.TotalStudents = totalStudents;
        ViewBag.TotalTeachers = totalTeachers;
        ViewBag.TotalClasses = totalClasses;
        ViewBag.TotalFeeAmount = totalFeeAmount;
        ViewBag.TotalPaid = totalPaid;
        ViewBag.TotalPending = totalPending;
        ViewBag.PresentToday = attendanceToday;
        ViewBag.AbsentToday = absentToday;

        return View();
    }
}
