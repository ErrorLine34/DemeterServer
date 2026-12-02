using Demeter.Server.Contracts;
using Demeter.Server.Models;
using Demeter.Server.Services;
using Microsoft.AspNetCore.Identity;

namespace Demeter.Server.Endpoints;

public static class LoginEndpoint
{
    public static void MapLoginEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/login", static async (
            LoginRequest request,
            UserManager<DemeterUser> userManager,
            SignInManager<DemeterUser> signInManager,
            SessionService sessionService) =>
        {
            // Trim the identifier to prevent whitespace-related issues
            var trimmedIdentifier = request.Identifier.Trim();

            // Find the user by username or email
            var user = trimmedIdentifier.Contains('@')
                ? await userManager.FindByEmailAsync(trimmedIdentifier)
                : await userManager.FindByNameAsync(trimmedIdentifier);

            // If the user is not found, perform timing-attack mitigation
            if (user is null)
            {
                SessionService.PerformTimingAttackMitigation();
                return Results.Unauthorized();
            }

            // Check the password
            var result = await signInManager.CheckPasswordSignInAsync(
                user, request.Password, lockoutOnFailure: true);

            // If the password is incorrect, return 401
            if (!result.Succeeded)
                return Results.Unauthorized();

            var (token, expiresAt) = await sessionService.CreateAsync(user, request.UserAgent);
            return Results.Ok(new LoginResponse(token, expiresAt));
        });
    }
}