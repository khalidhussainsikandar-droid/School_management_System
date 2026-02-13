using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_management_System.Data;
using School_management_System.Models;

namespace School_management_System.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ClassesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ClassesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var classes = await _context.Classes
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Section)
            .ToListAsync(cancellationToken);
        return View(classes);
    }

    public IActionResult Create() => View(new Class());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Class model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            _context.Classes.Add(model);
            await _context.SaveChangesAsync(cancellationToken);
            TempData["Success"] = "Class added successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var c = await _context.Classes.FindAsync(id, cancellationToken);
        return c == null ? NotFound() : View(c);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Class model, CancellationToken cancellationToken = default)
    {
        if (id != model.Id) return BadRequest();
        if (ModelState.IsValid)
        {
            _context.Classes.Update(model);
            await _context.SaveChangesAsync(cancellationToken);
            TempData["Success"] = "Class updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var c = await _context.Classes.FindAsync(id, cancellationToken);
        if (c == null) return NotFound();
        c.IsActive = false;
        await _context.SaveChangesAsync(cancellationToken);
        TempData["Success"] = "Class deactivated.";
        return RedirectToAction(nameof(Index));
    }
}
