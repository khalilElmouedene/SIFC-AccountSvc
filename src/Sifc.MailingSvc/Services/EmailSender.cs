using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Sifc.MailingSvc.Config;

namespace Sifc.MailingSvc.Services;


public class EmailSender(IOptions<SmtpConfiguration> configuration) : IMailService
{
    private readonly SmtpConfiguration _configuration = configuration.Value;

    public async Task<EmailResult> SendEmailAsync(string email, string subject, string htmlMessage)
    {
        try
        {
            var mimeMessage = CreateMimeMessage(email, subject, htmlMessage);

            using var smtpClient = new SmtpClient();
            await ConnectAndAuthenticateSmtpClientAsync(smtpClient);
            await smtpClient.SendAsync(mimeMessage);
            await smtpClient.DisconnectAsync(true);

            return new EmailResult
            {
                Success = true,
                Message = "Email sent successfully"
            };
        }
        catch (Exception ex)
        {
            return new EmailResult
            {
                Success = false,
                Message = "Failed to send email",
                Exception = ex
            };
        }
    }

    private MimeMessage CreateMimeMessage(string email, string subject, string htmlMessage)
    {
        var mimeMessage = new MimeMessage();
        mimeMessage.Sender = MailboxAddress.Parse(_configuration.From);
        mimeMessage.To.Add(MailboxAddress.Parse(email));
        mimeMessage.Subject = subject;
        mimeMessage.From.Add(MailboxAddress.Parse("Sifcom"));

        var bodyBuilder = new BodyBuilder { HtmlBody = htmlMessage };
        mimeMessage.Body = bodyBuilder.ToMessageBody();

        return mimeMessage;
    }

    private async Task ConnectAndAuthenticateSmtpClientAsync(SmtpClient smtpClient)
    {
        await smtpClient.ConnectAsync(_configuration.Host, _configuration.Port, SecureSocketOptions.StartTls);
        await smtpClient.AuthenticateAsync(_configuration.From, _configuration.Password);
    }
}
