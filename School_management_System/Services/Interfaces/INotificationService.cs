using School_management_System.Models;

namespace School_management_System.Services.Interfaces;

/// <summary>
/// Service for sending notifications and logging them in the database.
/// Integrates with Email service and prepares for SMS.
/// </summary>
public interface INotificationService
{
    Task SendAbsenceAlertAsync(int studentId, DateTime date, CancellationToken cancellationToken = default);
    Task SendFeeReminderAsync(int studentId, CancellationToken cancellationToken = default);
    Task<Notification> LogNotificationAsync(string type, string title, string message, string? recipientUserId, string? recipientEmail, int? studentId, int? parentId, string channel = "Email", CancellationToken cancellationToken = default);
}
