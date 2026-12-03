using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;

namespace Demeter.Server.Services.Email
{
    public record SmtpSettings(
        string Host, int Port, string Username, string Password, string SenderEmail, string SenderName);

    // Sends through any SMTP server, so it works with whichever email service the settings point to
    public class SmtpEmailSender(SmtpSettings settings, ILogger<SmtpEmailSender> logger) : IEmailSender
    {
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlMessage }.ToMessageBody();

            using var client = new SmtpClient { Timeout = 15_000 };
            try
            {
                await client.ConnectAsync(settings.Host, settings.Port, SecureSocketOptions.StartTlsWhenAvailable);
                await client.AuthenticateAsync(settings.Username, settings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Log the failure, never the message: it contains the confirmation or reset link
                logger.LogError(ex, "Could not send an email through SMTP host {Host}.", settings.Host);
                throw;
            }
        }
    }
}
