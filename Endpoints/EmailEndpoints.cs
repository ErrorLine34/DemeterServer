using Demeter.Server.Auth;
using Demeter.Server.Models;
using Demeter.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Security.Claims;

namespace Demeter.Server.Endpoints
{
    public static class EmailEndpoints
    {
        public static void MapEmailEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/email/confirmation", SendEmailConfirmation).RequireAuthorization();
            app.MapPost("/email/reset-password", SendPasswordResetEmail).RequireAuthorization();
            app.MapPost("/email/verify", SendEmailVerification).RequireAuthorization();
        }

        private static async Task<IResult> SendEmailConfirmation(
            ClaimsPrincipal principal,
            UserManager<DemeterUser> userManager,
            IEmailSender emailSender,
            HttpContext httpContext,
            ILogger logger)
        {
            var userId = principal.GetUserId();
            if (userId is null)
            {
                logger.LogError("SendEmailConfirmation called without a user id claim.");
                return Results.Problem("Session information is missing.", statusCode: 500);
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user is null)
            {
                logger.LogError("SendEmailConfirmation called with invalid user id: {UserId}", userId);
                return Results.Problem("User not found.", statusCode: 404);
            }

            // Generate a confirmation token and construct a secure callback URL
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            var callbackUrl = BuildCallbackUrl(httpContext, "confirm-email", userId, token);
            var emailBody = $"Please confirm your email by clicking this link: {callbackUrl}";
            await emailSender.SendEmailAsync(user.Email!, "Email Confirmation", emailBody);
            return Results.Ok(new { Message = "Confirmation email sent." });
        }

        private static async Task<IResult> SendPasswordResetEmail(
            ClaimsPrincipal principal,
            UserManager<DemeterUser> userManager,
            IEmailSender emailSender,
            HttpContext httpContext,
            ILogger logger)
        {
            var userId = principal.GetUserId();
            if (userId is null)
            {
                logger.LogWarning("SendPasswordResetEmail called without a user id claim.");
                // Same response even if userId is null to avoid revealing whether the user exists
                return Results.Ok(new { Message = "Password reset email sent." });
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user is null)
            {
                logger.LogWarning("SendPasswordResetEmail called with invalid user id: {UserId}", userId);
                // Same response even if user is null to avoid revealing whether the user exists
                return Results.Ok(new { Message = "Password reset email sent." });
            }

            // Generate a password reset token and construct a secure callback URL
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var callbackUrl = BuildCallbackUrl(httpContext, "reset-password", userId, token);
            var emailBody = $"Please reset your password by clicking this link: {callbackUrl}";
            await emailSender.SendEmailAsync(user.Email!, "Password Reset", emailBody);
            return Results.Ok(new { Message = "Password reset email sent." });
        }

        private static async Task<IResult> SendEmailVerification(
            ClaimsPrincipal principal,
            UserManager<DemeterUser> userManager,
            IEmailSender emailSender,
            HttpContext httpContext,
            ILogger logger)
        {
            var userId = principal.GetUserId();
            if (userId is null)
            {
                logger.LogError("SendEmailVerification called without a user id claim.");
                return Results.Problem("Session information is missing.", statusCode: 500);
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user is null)
            {
                logger.LogError("SendEmailVerification called with invalid user id: {UserId}", userId);
                return Results.Problem("User not found.", statusCode: 404);
            }

            // Generate an email verification token and construct a secure callback URL
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            var callbackUrl = BuildCallbackUrl(httpContext, "verify-email", userId, token);
            var emailBody = $"Please verify your email by clicking this link: {callbackUrl}";
            await emailSender.SendEmailAsync(user.Email!, "Email Verification", emailBody);
            return Results.Ok(new { Message = "Verification email sent." });
        }

        /// <summary>
        /// Builds a secure callback URL for email confirmation/verification tokens.
        /// The token is passed as a URL parameter and should be consumed by the client application.
        /// </summary>
        private static string BuildCallbackUrl(HttpContext httpContext, string action, string userId, string token)
        {
            var request = httpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";

            // URL-encode the token to handle special characters safely
            var encodedToken = System.Web.HttpUtility.UrlEncode(token);

            // Construct the callback URL pointing to the client application
            return $"{baseUrl}/auth/callback?action={action}&userId={userId}&token={encodedToken}";
        }
    }
}
