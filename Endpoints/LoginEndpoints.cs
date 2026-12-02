using Demeter.Server.Contracts;
using Demeter.Server.Models;
using Demeter.Server.Services;
using Microsoft.AspNetCore.Identity;
using static Demeter.Server.Contracts.ApiResults;

namespace Demeter.Server.Endpoints;

public static class LoginEndpoints
{

    public static void MapLoginEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/login", static async (
            HttpContext context,
            LoginRequest request,
            UserManager<DemeterUser> userManager,
            SignInManager<DemeterUser> signInManager,
            SessionService sessionService) =>
        {

            var userAgent = context.Request.Headers["User-Agent"].ToString();
            if (string.IsNullOrWhiteSpace(userAgent))
            {
                userAgent = "Unknown";
            }

            // Keep the value within the column limit so the insert cannot fail
            if (userAgent.Length > UserSession.UserAgentMaxLength)
            {
                userAgent = userAgent.Substring(0, UserSession.UserAgentMaxLength);
            }

            // Trim the identifier to prevent whitespace-related issues
            var trimmedIdentifier = request.Identifier.Trim();

            // Find the user by username or email
            var user = trimmedIdentifier.Contains('@')
                ? await userManager.FindByEmailAsync(trimmedIdentifier)
                : await userManager.FindByNameAsync(trimmedIdentifier);

            // If the user is not found
            if (user is null)
                return InvalidCredentials();

            // Check the password
            var result = await signInManager.CheckPasswordSignInAsync(
                user, request.Password, lockoutOnFailure: true);

            // If authentication fails, return 401
            if (!result.Succeeded)
            {
                return InvalidCredentials();
            }

            var (token, expiresAt) = await sessionService.CreateAsync(user, userAgent);
            return Results.Ok(new LoginResponse(token, expiresAt));
        }).RequireRateLimiting("auth");
    }
}