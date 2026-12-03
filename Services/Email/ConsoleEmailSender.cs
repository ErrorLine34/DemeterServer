using Demeter.Server.Models;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Demeter.Server.Services.Email
{
    public class ConsoleEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlBody)
        {
            Console.WriteLine($"Sending email to {email}: {subject}");
            return Task.CompletedTask;
        }

        internal async Task SendEmailConfirmationAsync(DemeterUser user, string token)
        {
            Console.WriteLine($"Sending email confirmation to {user.Email}: {token}");
            await Task.CompletedTask;
        }
    }
}
