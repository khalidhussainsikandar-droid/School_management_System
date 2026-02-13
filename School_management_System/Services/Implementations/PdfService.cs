using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using School_management_System.Data;
using School_management_System.Services.Interfaces;

namespace School_management_System.Services.Implementations;

public class PdfService : IPdfService
{
    private readonly ApplicationDbContext _context;

    public PdfService(ApplicationDbContext context) => _context = context;

    static PdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community; // Free for community use
    }

    public async Task<byte[]> GenerateReportCardPdfAsync(int studentId, int academicYear, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students
            .Include(s => s.Grades)
            .ThenInclude(g => g.Exam)
            .ThenInclude(e => e!.Class)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null) return Array.Empty<byte>();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(11));
                page.Header().Text($"Report Card - {student.FullName}").Bold().FontSize(18);
                page.Content().Column(col =>
                {
                    col.Item().Text($"Academic Year: {academicYear}").Bold();
                    col.Item().PaddingVertical(10);
                    var grades = student.Grades.Where(g => g.Exam?.Class != null).ToList();
                    foreach (var g in grades)
                    {
                        col.Item().Row(r =>
                        {
                            r.RelativeItem().Text(g.Exam?.Name ?? "");
                            r.RelativeItem().Text(g.MarksObtained.ToString("F1"));
                            r.RelativeItem().Text(g.GradeLetter ?? "-");
                        });
                    }
                });
            });
        });
        return document.GeneratePdf();
    }

    public async Task<byte[]> GenerateTimetablePdfAsync(int classId, CancellationToken cancellationToken = default)
    {
        var timetables = await _context.Timetables
            .Include(t => t.Class)
            .Include(t => t.Teacher)
            .Where(t => t.ClassId == classId)
            .OrderBy(t => t.DayOfWeek)
            .ThenBy(t => t.Period)
            .ToListAsync(cancellationToken);
        var className = timetables.FirstOrDefault()?.Class?.DisplayName ?? "Class";

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.Header().Text($"Timetable - {className}").Bold().FontSize(18);
                page.Content().Table(t =>
                {
                    t.ColumnsDefinition(c =>
                    {
                        c.ConstantColumn(80);
                        c.RelativeColumn();
                        c.RelativeColumn();
                        c.RelativeColumn();
                    });
                    t.Header(h =>
                    {
                        h.Cell().Element(CellStyle).Text("Day");
                        h.Cell().Element(CellStyle).Text("Period");
                        h.Cell().Element(CellStyle).Text("Subject");
                        h.Cell().Element(CellStyle).Text("Teacher");
                    });
                    foreach (var tt in timetables)
                    {
                        t.Cell().Element(CellStyle).Text(tt.DayOfWeek);
                        t.Cell().Element(CellStyle).Text(tt.Period);
                        t.Cell().Element(CellStyle).Text(tt.Subject);
                        t.Cell().Element(CellStyle).Text(tt.Teacher?.FullName ?? "-");
                    }
                });
            });
        });

        static IContainer CellStyle(IContainer c) => c.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5);
        return document.GeneratePdf();
    }

    public async Task<byte[]> GenerateFeeReportPdfAsync(int? studentId, DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default)
    {
        var query = _context.Fees
            .Include(f => f.Student)
            .Include(f => f.Payments)
            .AsQueryable();
        if (studentId.HasValue) query = query.Where(f => f.StudentId == studentId.Value);
        if (fromDate.HasValue) query = query.Where(f => f.DueDate >= fromDate.Value);
        if (toDate.HasValue) query = query.Where(f => f.DueDate <= toDate.Value);
        var fees = await query.ToListAsync(cancellationToken);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.Header().Text("Fee Report").Bold().FontSize(18);
                page.Content().Table(t =>
                {
                    t.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn();
                        c.ConstantColumn(80);
                        c.ConstantColumn(80);
                        c.ConstantColumn(80);
                    });
                    t.Header(h =>
                    {
                        h.Cell().Element(CellStyle).Text("Student");
                        h.Cell().Element(CellStyle).Text("Amount");
                        h.Cell().Element(CellStyle).Text("Paid");
                        h.Cell().Element(CellStyle).Text("Status");
                    });
                    foreach (var f in fees)
                    {
                        var paid = f.Payments?.Sum(p => p.Amount) ?? 0;
                        var total = f.Amount + f.LateFeeAmount;
                        var status = paid >= total ? "Paid" : paid > 0 ? "Partial" : "Pending";
                        t.Cell().Element(CellStyle).Text(f.Student?.FullName ?? "");
                        t.Cell().Element(CellStyle).Text(total.ToString("C2"));
                        t.Cell().Element(CellStyle).Text(paid.ToString("C2"));
                        t.Cell().Element(CellStyle).Text(status);
                    }
                });
            });
        });

        static IContainer CellStyle(IContainer c) => c.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5);
        return document.GeneratePdf();
    }
}
