using Microsoft.EntityFrameworkCore;
using School_management_System.Data;
using School_management_System.Models;
using School_management_System.Services.Interfaces;

namespace School_management_System.Services.Implementations;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        ApplicationDbContext context,
        IEmailService emailService,
        ILogger<NotificationService> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task SendAbsenceAlertAsync(int studentId, DateTime date, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students
            .Include(s => s.ParentStudents)
            .ThenInclude(ps => ps.Parent)
            .ThenInclude(p => p!.User)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

        if (student == null)
        {
            _logger.LogWarning("Student {StudentId} not found for absence alert", studentId);
            return;
        }

        var parents = student.ParentStudents.Select(ps => ps.Parent).ToList();
        if (parents.Count == 0)
        {
            _logger.LogWarning("No parents linked for student {StudentId}", studentId);
            return;
        }

        foreach (var parent in parents)
        {
            var email = parent.Email ?? parent.User?.Email;
            if (string.IsNullOrEmpty(email)) continue;

            var sent = await _emailService.SendAbsenceAlertAsync(
                studentId, date, student.FullName, email, cancellationToken);

            await LogNotificationAsync(
                type: "AbsenceAlert",
                title: $"Absence: {student.FullName} - {date:MMM dd, yyyy}",
                message: $"Student was absent on {date:MMMM dd, yyyy}",
                recipientUserId: parent.UserId,
                recipientEmail: email,
                studentId: studentId,
                parentId: parent.Id,
                channel: "Email",
                cancellationToken: cancellationToken);
        }
    }

    public async Task SendFeeReminderAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var pendingFee = await _context.Fees
            .Include(f => f.Student)
            .ThenInclude(s => s!.ParentStudents)
            .ThenInclude(ps => ps.Parent)
            .ThenInclude(p => p!.User)
            .Include(f => f.Payments)
            .Where(f => f.StudentId == studentId && f.Status != "Paid")
            .OrderBy(f => f.DueDate)
            .FirstOrDefaultAsync(cancellationToken);

        if (pendingFee == null) return;

        var parents = pendingFee.Student?.ParentStudents?.Select(ps => ps.Parent).ToList() ?? new List<Parent>();
        var totalDue = pendingFee.TotalAmount - (pendingFee.Payments?.Sum(p => p.Amount) ?? 0);
        if (totalDue <= 0) return;

        foreach (var parent in parents)
        {
            var email = parent.Email ?? parent.User?.Email;
            if (string.IsNullOrEmpty(email)) continue;

            await _emailService.SendFeeReminderAsync(studentId, email, totalDue, pendingFee.DueDate, cancellationToken);
            await LogNotificationAsync(
                type: "FeeReminder",
                title: $"Fee Reminder: {totalDue:C} due by {pendingFee.DueDate:MMM dd}",
                message: $"Payment of {totalDue:C} is due.",
                recipientUserId: parent.UserId,
                recipientEmail: email,
                studentId: studentId,
                parentId: parent.Id,
                channel: "Email",
                cancellationToken: cancellationToken);
        }
    }

    public async Task<Notification> LogNotificationAsync(
        string type,
        string title,
        string message,
        string? recipientUserId,
        string? recipientEmail,
        int? studentId,
        int? parentId,
        string channel = "Email",
        CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            Type = type,
            Title = title,
            Message = message,
            RecipientUserId = recipientUserId,
            RecipientEmail = recipientEmail,
            StudentId = studentId,
            ParentId = parentId,
            SentAt = DateTime.UtcNow,
            Channel = channel,
            Status = "Sent"
        };
        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync(cancellationToken);
        return notification;
    }
}
