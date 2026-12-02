using Demeter.Server.Contracts;
using Demeter.Server.Models;
using Microsoft.AspNetCore.Identity;

namespace Demeter.Server.Endpoints;

public static class RegisterEndpoint
{
    public static void MapRegisterEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/register", async (
        UserManager<DemeterUser> userManager,
        RegisterRequest request,
        ILogger<DemeterUser> logger) =>
            {
                var user = new DemeterUser
                {
                    UserName = request.Username,
                    Email = request.Email,
                    DisplayName = request.DisplayName
                };

                var result = await userManager.CreateAsync(user, request.Password);

                if (result.Succeeded)
                    return Results.StatusCode(StatusCodes.Status201Created);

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

                    if (!fieldErrors.ContainsKey(field))
                        fieldErrors[field] = new List<string>();

                    fieldErrors[field].Add(error.Description);
                }

                if (fieldErrors.Count == 0)
                    return Results.BadRequest(new { Message = "Registration failed." });

                var response = fieldErrors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray());
                return Results.ValidationProblem(response);
            }).RequireRateLimiting("auth");
    }

    // Which form field an Identity error belongs to. Null means "do not show it".
    private static string? FieldFor(IdentityError error)
    {
        if (error.Code == nameof(IdentityErrorDescriber.DuplicateUserName))
            return "Username";

        if (error.Code.StartsWith("Password", StringComparison.Ordinal))
            return "Password";

        return null;
    }
}