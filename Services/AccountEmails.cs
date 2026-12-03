using Demeter.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;

namespace Demeter.Server.Services
{
    // Builds and sends the emails an account can receive
    public class AccountEmails(
        UserManager<DemeterUser> userManager,
        IEmailSender emailSender,
        IConfiguration configuration)
    {
        // The address of the client app
        private string ClientBaseUrl =>
            (configuration["Client:BaseUrl"]
                ?? throw new InvalidOperationException("Set Client:BaseUrl (user secrets or environment variable)."))
            .TrimEnd('/');

        public static string ServerBaseUrl(HttpRequest request) =>
            $"{request.Scheme}://{request.Host}";

        // Where the client shows the result of a confirmation
        public string ConfirmationResultUrl(bool succeeded) =>
            $"{ClientBaseUrl}/email-confirmed?status={(succeeded ? "success" : "invalid")}";

        public async Task SendConfirmationAsync(DemeterUser user, string serverBaseUrl)
        {
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

            var link = $"{serverBaseUrl}/email/confirm"
                + $"?userId={Uri.EscapeDataString(user.Id)}"
                + $"&token={Uri.EscapeDataString(token)}";

            var body = BuildBody("Please confirm your email address.", "Confirm email", link);
            await emailSender.SendEmailAsync(user.Email!, "Confirm your email", body);
        }

        public async Task SendPasswordResetAsync(DemeterUser user)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            // This link opens a form in the client
            var link = $"{ClientBaseUrl}/reset-password"
                + $"?userId={Uri.EscapeDataString(user.Id)}"
                + $"&token={Uri.EscapeDataString(token)}";

            var body = BuildBody("You asked to reset your password.", "Choose a new password", link);
            await emailSender.SendEmailAsync(user.Email!, "Reset your password", body);
        }

        private static string BuildBody(string message, string linkText, string url)
        {
            var safeUrl = WebUtility.HtmlEncode(url);

            return $"<p>{message}</p>"
                + $"<p><a href=\"{safeUrl}\">{linkText}</a></p>"
                + "<p>If you did not ask for this, you can ignore this email.</p>";
        }
    }
}