using System.Data;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using School_management_System.Data;
using School_management_System.Services.Interfaces;

namespace School_management_System.Services.Implementations;

public class ExcelExportService : IExcelExportService
{
    private readonly ApplicationDbContext _context;

    public ExcelExportService(ApplicationDbContext context) => _context = context;

    public async Task<byte[]> ExportStudentsToExcelAsync(CancellationToken cancellationToken = default)
    {
        var students = await _context.Students
            .Include(s => s.StudentClasses)
            .ThenInclude(sc => sc.Class)
            .Where(s => s.IsActive)
            .OrderBy(s => s.LastName)
            .ToListAsync(cancellationToken);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Students");
        ws.Cell(1, 1).Value = "ID";
        ws.Cell(1, 2).Value = "First Name";
        ws.Cell(1, 3).Value = "Last Name";
        ws.Cell(1, 4).Value = "Email";
        ws.Cell(1, 5).Value = "Phone";
        ws.Cell(1, 6).Value = "Class";
        ws.Range(1, 1, 1, 6).Style.Font.Bold = true;
        var row = 2;
        foreach (var s in students)
        {
            ws.Cell(row, 1).Value = s.Id;
            ws.Cell(row, 2).Value = s.FirstName;
            ws.Cell(row, 3).Value = s.LastName;
            ws.Cell(row, 4).Value = s.Email ?? "";
            ws.Cell(row, 5).Value = s.Phone ?? "";
            ws.Cell(row, 6).Value = s.StudentClasses.FirstOrDefault(sc => sc.IsActive)?.Class?.DisplayName ?? "";
            row++;
        }
        ws.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        wb.SaveAs(stream, false);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportFeeReportToExcelAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var query = _context.Fees
            .Include(f => f.Student)
            .Include(f => f.Payments)
            .AsQueryable();
        if (from.HasValue) query = query.Where(f => f.DueDate >= from.Value);
        if (to.HasValue) query = query.Where(f => f.DueDate <= to.Value);
        var fees = await query.OrderBy(f => f.Student!.LastName).ToListAsync(cancellationToken);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Fee Report");
        ws.Cell(1, 1).Value = "Student";
        ws.Cell(1, 2).Value = "Fee Type";
        ws.Cell(1, 3).Value = "Amount";
        ws.Cell(1, 4).Value = "Due Date";
        ws.Cell(1, 5).Value = "Paid";
        ws.Cell(1, 6).Value = "Status";
        ws.Range(1, 1, 1, 6).Style.Font.Bold = true;
        var row = 2;
        foreach (var f in fees)
        {
            var paid = f.Payments?.Sum(p => p.Amount) ?? 0;
            var total = f.Amount + f.LateFeeAmount;
            var status = paid >= total ? "Paid" : paid > 0 ? "Partial" : "Pending";
            ws.Cell(row, 1).Value = f.Student?.FullName ?? "";
            ws.Cell(row, 2).Value = f.FeeType;
            ws.Cell(row, 3).Value = (double)total;
            ws.Cell(row, 4).Value = f.DueDate;
            ws.Cell(row, 5).Value = (double)paid;
            ws.Cell(row, 6).Value = status;
            row++;
        }
        ws.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        wb.SaveAs(stream, false);
        return stream.ToArray();
    }

    public Task<byte[]> ExportDataTableToExcelAsync(DataTable data, string sheetName = "Sheet1", CancellationToken cancellationToken = default)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(sheetName);
        ws.Cell(1, 1).InsertTable(data);
        ws.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        wb.SaveAs(stream, false);
        return Task.FromResult(stream.ToArray());
    }
}
