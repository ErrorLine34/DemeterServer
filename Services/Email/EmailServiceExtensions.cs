using Demeter.Server.secrets;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Demeter.Server.Services.Email
{
    public static class EmailServiceExtensions
    {
        // SMTP settings come from .secrets/EmailKeys.cs. With no host, emails are only logged, and only in Development.
        public static IServiceCollection AddEmailSender(this IServiceCollection services, IHostEnvironment environment)
        {
            if (string.IsNullOrWhiteSpace(EmailKeys.SMTP_HOST))
            {
                if (!environment.IsDevelopment())
                    throw new InvalidOperationException("EmailKeys.SMTP_HOST is empty. Fill in .secrets/EmailKeys.cs.");

                return services.AddSingleton<IEmailSender, ConsoleEmailSender>();
            }

            if (string.IsNullOrWhiteSpace(EmailKeys.SENDER_EMAIL))
                throw new InvalidOperationException("EmailKeys.SENDER_EMAIL is empty. Fill in .secrets/EmailKeys.cs.");

            services.AddSingleton(new SmtpSettings(
                EmailKeys.SMTP_HOST, EmailKeys.SMTP_PORT, EmailKeys.SMTP_USERNAME, EmailKeys.SMTP_PASSWORD,
                EmailKeys.SENDER_EMAIL, EmailKeys.SENDER_NAME));
            return services.AddSingleton<IEmailSender, SmtpEmailSender>();
        }
    }
}
