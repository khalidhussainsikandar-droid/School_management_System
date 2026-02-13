using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_management_System.Data;
using School_management_System.Models;
using School_management_System.Services.Interfaces;
using School_management_System.ViewModels;
using StudentEntity = School_management_System.Models.Student;

namespace School_management_System.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class StudentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IExcelExportService _excelExport;

    public StudentsController(ApplicationDbContext context, IWebHostEnvironment env, IExcelExportService excelExport)
    {
        _context = context;
        _env = env;
        _excelExport = excelExport;
    }

    [HttpGet]
    public async Task<IActionResult> ExportExcel(CancellationToken cancellationToken = default)
    {
        var bytes = await _excelExport.ExportStudentsToExcelAsync(cancellationToken);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Students.xlsx");
    }

    public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = _context.Students
            .Include(s => s.StudentClasses)
            .ThenInclude(sc => sc.Class)
            .Where(s => s.IsActive)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(term) ||
                s.LastName.ToLower().Contains(term) ||
                (s.Email != null && s.Email.ToLower().Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);
        var students = await query
            .OrderBy(s => s.LastName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StudentViewModel
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                DateOfBirth = s.DateOfBirth,
                Gender = s.Gender,
                Email = s.Email,
                Phone = s.Phone,
                PhotoPath = s.PhotoPath,
                IsActive = s.IsActive,
                ClassName = s.StudentClasses
                    .Where(sc => sc.IsActive)
                    .Select(sc => sc.Class.DisplayName)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        ViewBag.Search = search;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.Total = total;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);

        return View(students);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
    {
        ViewBag.Classes = await _context.Classes
            .Where(c => c.IsActive)
            .Select(c => new { c.Id, Name = c.DisplayName })
            .ToListAsync(cancellationToken);
        return View(new StudentViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentViewModel model, int? classId, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var student = new StudentEntity
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Address = model.Address,
                Phone = model.Phone,
                Email = model.Email,
                IsActive = model.IsActive,
                PhotoPath = await SavePhotoAsync(model.Photo, cancellationToken)
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync(cancellationToken);

            if (classId.HasValue)
            {
                _context.StudentClasses.Add(new StudentClass
                {
                    StudentId = student.Id,
                    ClassId = classId.Value,
                    EnrolledAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync(cancellationToken);
            }

            TempData["Success"] = "Student added successfully.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Classes = await _context.Classes.Where(c => c.IsActive).Select(c => new { c.Id, Name = c.DisplayName }).ToListAsync(cancellationToken);
        return View(model);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students
            .Include(s => s.StudentClasses)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (student == null) return NotFound();

        ViewBag.Classes = await _context.Classes.Where(c => c.IsActive).Select(c => new { c.Id, Name = c.DisplayName }).ToListAsync(cancellationToken);

        return View(new StudentViewModel
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            DateOfBirth = student.DateOfBirth,
            Gender = student.Gender,
            Address = student.Address,
            Phone = student.Phone,
            Email = student.Email,
            PhotoPath = student.PhotoPath,
            IsActive = student.IsActive,
            ClassId = student.StudentClasses.FirstOrDefault(sc => sc.IsActive)?.ClassId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentViewModel model, int? classId, CancellationToken cancellationToken = default)
    {
        if (id != model.Id) return BadRequest();
        var student = await _context.Students.Include(s => s.StudentClasses).FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (student == null) return NotFound();

        if (ModelState.IsValid)
        {
            student.FirstName = model.FirstName;
            student.LastName = model.LastName;
            student.DateOfBirth = model.DateOfBirth;
            student.Gender = model.Gender;
            student.Address = model.Address;
            student.Phone = model.Phone;
            student.Email = model.Email;
            student.IsActive = model.IsActive;
            if (model.Photo != null)
                student.PhotoPath = await SavePhotoAsync(model.Photo, cancellationToken);

            if (classId.HasValue)
            {
                var existing = student.StudentClasses.FirstOrDefault(sc => sc.IsActive);
                if (existing != null)
                {
                    if (existing.ClassId != classId.Value) { existing.IsActive = false; }
                    else { /* no change */ }
                }
                if (existing == null || existing.ClassId != classId.Value)
                {
                    _context.StudentClasses.Add(new StudentClass { StudentId = student.Id, ClassId = classId.Value, EnrolledAt = DateTime.UtcNow });
                }
            }
            await _context.SaveChangesAsync(cancellationToken);
            TempData["Success"] = "Student updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Classes = await _context.Classes.Where(c => c.IsActive).Select(c => new { c.Id, Name = c.DisplayName }).ToListAsync(cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students.FindAsync(id, cancellationToken);
        if (student == null) return NotFound();
        student.IsActive = false;
        await _context.SaveChangesAsync(cancellationToken);
        TempData["Success"] = "Student deactivated successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string?> SavePhotoAsync(IFormFile? photo, CancellationToken cancellationToken)
    {
        if (photo == null || photo.Length == 0) return null;
        var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
        if (ext is not ".jpg" and not ".jpeg" and not ".png" and not ".gif") return null;
        var fileName = $"{Guid.NewGuid()}{ext}";
        var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", "students");
        Directory.CreateDirectory(uploadsPath);
        var filePath = Path.Combine(uploadsPath, fileName);
        await using var stream = new FileStream(filePath, FileMode.Create);
        await photo.CopyToAsync(stream, cancellationToken);
        return fileName;
    }
}
