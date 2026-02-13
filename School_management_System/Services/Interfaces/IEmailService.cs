namespace School_management_System.Services.Interfaces;

/// <summary>
/// Service for sending emails (notifications, alerts, reminders).
/// </summary>
public interface IEmailService
{
    Task<bool> SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
    Task<bool> SendAbsenceAlertAsync(int studentId, DateTime date, string studentName, string parentEmail, CancellationToken cancellationToken = default);
    Task<bool> SendFeeReminderAsync(int studentId, string parentEmail, decimal amount, DateTime dueDate, CancellationToken cancellationToken = default);
}
