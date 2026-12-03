using Demeter.Server.Contracts;
using Demeter.Server.Models;
using Demeter.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demeter.Server.Endpoints;

public static class RegisterEndpoints
{
    public static void MapRegisterEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/register", async (
            HttpContext context,
            UserManager<DemeterUser> userManager,
            RegisterRequest request,
            AccountEmails accountEmails,
            ILogger<DemeterUser> logger) =>
        {
            var user = new DemeterUser
            {
                UserName = request.Username,
                Email = request.Email,
                DisplayName = request.DisplayName
            };

            var result = await CreateUserAsync(userManager, user, request.Password);

            if (result.Succeeded)
            {
                await TrySendConfirmationAsync(
                    accountEmails, user, AccountEmails.ServerBaseUrl(context.Request), logger);

                return Results.StatusCode(StatusCodes.Status201Created);
            }

            var fieldErrors = new Dictionary<string, List<string>>();

            foreach (var error in result.Errors)
            {
                var field = FieldFor(error);

                if (field is null)
                {
                    // Not shown to the user (for example a duplicate email), but visible in the logs.
                    logger.LogInformation("Registration rejected with code {Code}.", error.Code);
                    continue;
                }

                if (!fieldErrors.TryGetValue(field, out var messages))
                    fieldErrors[field] = messages = [];

                messages.Add(error.Description);
            }

            if (fieldErrors.Count == 0)
                return Results.BadRequest(new { Message = "Registration failed." });

            return Results.ValidationProblem(
                fieldErrors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray()));

        }).RequireRateLimiting("auth");
    }

    // The account already exists at this point so a failed email wont turn into a failed signup
    private static async Task TrySendConfirmationAsync(
        AccountEmails accountEmails, DemeterUser user, string serverBaseUrl, ILogger logger)
    {
        try
        {
            await accountEmails.SendConfirmationAsync(user, serverBaseUrl);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not send the confirmation email to user {UserId}.", user.Id);
        }
    }

    // Identifies Duplicates, and reports even under the default Identity error messages
    private static async Task<IdentityResult> CreateUserAsync(
        UserManager<DemeterUser> userManager, DemeterUser user, string password)
    {
        try
        {
            return await userManager.CreateAsync(user, password);
        }
        catch (DbUpdateException)
        {
            // If the username now exists, the insert lost a race
            if (await userManager.FindByNameAsync(user.UserName!) is not null)
                return IdentityResult.Failed(new IdentityErrorDescriber().DuplicateUserName(user.UserName!));

            // If the email now exists, the insert lost a race
            if (await userManager.FindByEmailAsync(user.Email!) is not null)
                return IdentityResult.Failed(new IdentityErrorDescriber().DuplicateEmail(user.Email!));

            throw;
        }
    }

    // Which form field an Identity error belongs to
    private static string? FieldFor(IdentityError error)
    {
        if (error.Code == nameof(IdentityErrorDescriber.DuplicateUserName))
            return "Username";

        if (error.Code.StartsWith("Password", StringComparison.Ordinal))
            return "Password";

        return null;
    }
}