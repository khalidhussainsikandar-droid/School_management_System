using System.Data;

namespace School_management_System.Services.Interfaces;

public interface IExcelExportService
{
    Task<byte[]> ExportStudentsToExcelAsync(CancellationToken cancellationToken = default);
    Task<byte[]> ExportFeeReportToExcelAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
    Task<byte[]> ExportDataTableToExcelAsync(DataTable data, string sheetName = "Sheet1", CancellationToken cancellationToken = default);
}
