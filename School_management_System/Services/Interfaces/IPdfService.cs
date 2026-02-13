namespace School_management_System.Services.Interfaces;

public interface IPdfService
{
    Task<byte[]> GenerateReportCardPdfAsync(int studentId, int academicYear, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateTimetablePdfAsync(int classId, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateFeeReportPdfAsync(int? studentId, DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
}
