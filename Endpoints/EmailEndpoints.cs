using Demeter.Server.Auth;
using Demeter.Server.Contracts;
using Demeter.Server.Models;
using Demeter.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Demeter.Server.Endpoints
{
    public static class EmailEndpoints
    {
        public static void MapEmailEndpoints(this IEndpointRouteBuilder app)
        {
            // Logged in user asks for a new confirmation email.
            app.MapPost("/email/confirmation", ResendConfirmation)
                .RequireAuthorization()
                .RequireRateLimiting("auth");

            // The link in the confirmation email. The server checks the token, then redirects to the client.
            app.MapGet("/email/confirm", ConfirmEmail)
                .RequireRateLimiting("auth");

            // Someone who forgot their password asks for a reset email. Not logged in.
            app.MapPost("/email/forgot-password", ForgotPassword)
                .RequireRateLimiting("auth");

            // The reset form posts here. The token in the emailed link is the proof, so no login is needed.
            app.MapPost("/email/reset-password", ResetPassword)
                .RequireRateLimiting("auth");
        }

        private static async Task<IResult> ResendConfirmation(
            ClaimsPrincipal principal,
            HttpContext httpContext,
            UserManager<DemeterUser> userManager,
            AccountEmails accountEmails,
            ILogger<DemeterUser> logger)
        {
            var userId = principal.GetUserId();
            if (userId is null)
            {
                logger.LogError("ResendConfirmation called without a user id claim.");
                return Results.Problem("Session information is missing.", statusCode: 500);
            }

            var user = await userManager.FindByIdAsync(userId.Value.ToString());
            if (user is null)
            {
                logger.LogError("ResendConfirmation called with unknown user id: {UserId}", userId);
                return Results.NotFound(new ApiResults.Response("UserNotFound", "User not found."));
            }

            if (user.EmailConfirmed)
                return Results.Ok(new { Message = "Your email is already confirmed." });

            try
            {
                await accountEmails.SendConfirmationAsync(user, AccountEmails.ServerBaseUrl(httpContext.Request));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Could not send the confirmation email to user {UserId}.", userId);
                return Results.Problem("The email could not be sent. Try again later.", statusCode: 503);
            }

            return Results.Ok(new { Message = "Confirmation email sent." });
        }

        private static async Task<IResult> ConfirmEmail(
            [FromQuery] string? userId,
            [FromQuery] string? token,
            UserManager<DemeterUser> userManager,
            AccountEmails accountEmails,
            ILogger<DemeterUser> logger)
        {
            // A missing value, an unknown user and a bad token all look the same to the person clicking the link.
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                logger.LogWarning("ConfirmEmail called with a missing userId or token.");
                return Results.Redirect(accountEmails.ConfirmationResultUrl(succeeded: false));
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user is null)
            {
                logger.LogWarning("ConfirmEmail called with unknown user id: {UserId}", userId);
                return Results.Redirect(accountEmails.ConfirmationResultUrl(succeeded: false));
            }

            if (user.EmailConfirmed)
                return Results.Redirect(accountEmails.ConfirmationResultUrl(succeeded: true));

            var result = await userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
                logger.LogWarning("Email confirmation failed for user {UserId}: {Codes}",
                    userId, string.Join(", ", result.Errors.Select(e => e.Code)));

            return Results.Redirect(accountEmails.ConfirmationResultUrl(result.Succeeded));
        }


        private static async Task<IResult> ForgotPassword(
            ForgottenPasswordRequest request,
            UserManager<DemeterUser> userManager,
            AccountEmails accountEmails,
            ILogger<DemeterUser> logger)
        {
            var user = await userManager.FindByEmailAsync(request.Email.Trim());

            if (user is null)
            {
                logger.LogInformation("Password reset requested for an email with no account.");
            }
            else
            {
                try
                {
                    await accountEmails.SendPasswordResetAsync(user);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Could not send the password reset email to user {UserId}.", user.Id);
                }
            }

            // The same answer whether or not the account exists, so this cannot be used to find accounts.
            return Results.Ok(new { Message = "If an account with that email exists, a reset link has been sent." });
        }

        private static async Task<IResult> ResetPassword(
            Contracts.ResetPasswordRequest request,
            UserManager<DemeterUser> userManager,
            SessionService sessions,
            ILogger<DemeterUser> logger)
        {
            var user = await userManager.FindByIdAsync(request.UserId);
            if (user is null)
            {
                logger.LogWarning("ResetPassword called with unknown user id: {UserId}", request.UserId);
                return InvalidResetLink();
            }

            var result = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);

            if (result.Succeeded)
            {
                // Anyone who was logged in with the old password is logged out.
                var revoked = await sessions.RevokeAllAsync(user.Id);
                logger.LogInformation("Password reset for user {UserId}. Revoked {Count} sessions.", user.Id, revoked);
                return Results.NoContent();
            }

            // A password that breaks the rules is shown to the person, so they can pick another one.
            var passwordErrors = result.Errors
                .Where(e => e.Code.StartsWith("Password", StringComparison.Ordinal))
                .Select(e => e.Description)
                .ToArray();

            if (passwordErrors.Length > 0)
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["Password"] = passwordErrors });

            logger.LogWarning("Password reset rejected for user {UserId}: {Codes}",
                user.Id, string.Join(", ", result.Errors.Select(e => e.Code)));
            return InvalidResetLink();
        }

        private static IResult InvalidResetLink() =>
            Results.BadRequest(new ApiResults.Response(
                "InvalidResetLink",
                "This reset link is invalid or has expired."));
    }
}