using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using School_management_System.Services.Interfaces;

namespace School_management_System.Services.Implementations;

public class SmtpSettings
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
    public string FromEmail { get; set; } = "";
    public string FromName { get; set; } = "School Management System";
}

public class EmailService : IEmailService
{
    private readonly SmtpSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(_settings.UserName) || string.IsNullOrEmpty(_settings.Password))
        {
            _logger.LogWarning("SMTP not configured. Email not sent to {To}", to);
            return false;
        }

        try
        {
            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                EnableSsl = _settings.EnableSsl,
                Credentials = new NetworkCredential(_settings.UserName, _settings.Password)
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(to);

            await client.SendMailAsync(mailMessage, cancellationToken);
            _logger.LogInformation("Email sent to {To}, Subject: {Subject}", to, subject);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To}", to);
            return false;
        }
    }

    public async Task<bool> SendAbsenceAlertAsync(int studentId, DateTime date, string studentName, string parentEmail, CancellationToken cancellationToken = default)
    {
        var subject = $"Absence Alert: {studentName} was absent on {date:MMM dd, yyyy}";
        var body = $@"
            <h2>Absence Notification</h2>
            <p>Dear Parent/Guardian,</p>
            <p>This is to inform you that <strong>{studentName}</strong> was marked <strong>absent</strong> on <strong>{date:MMMM dd, yyyy}</strong>.</p>
            <p>If you have any questions, please contact the school administration.</p>
            <p>Best regards,<br/>School Management System</p>";
        return await SendEmailAsync(parentEmail, subject, body, cancellationToken);
    }

    public async Task<bool> SendFeeReminderAsync(int studentId, string parentEmail, decimal amount, DateTime dueDate, CancellationToken cancellationToken = default)
    {
        var subject = $"Fee Reminder: Payment of {amount:C} due by {dueDate:MMM dd, yyyy}";
        var body = $@"
            <h2>Fee Reminder</h2>
            <p>Dear Parent/Guardian,</p>
            <p>This is a friendly reminder that a fee payment of <strong>{amount:C}</strong> is due by <strong>{dueDate:MMMM dd, yyyy}</strong>.</p>
            <p>Please make the payment at your earliest convenience to avoid late fees.</p>
            <p>Best regards,<br/>School Management System</p>";
        return await SendEmailAsync(parentEmail, subject, body, cancellationToken);
    }
}
