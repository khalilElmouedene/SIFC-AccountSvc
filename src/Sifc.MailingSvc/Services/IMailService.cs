namespace Sifc.MailingSvc.Services;

public interface IMailService
{
    Task<EmailResult> SendEmailAsync(string email, string subject, string htmlMessage);
}