using Demeter.Server.Contracts;
using Demeter.Server.Models;
using Microsoft.AspNetCore.Identity;

namespace Demeter.Server.Endpoints;

public static class RegisterEndpoint
{
    public static void MapRegisterEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/register", async (UserManager<DemeterUser> userManager, RegisterRequest request) =>
        {
            var user = new DemeterUser
            {
                UserName = request.Username,
                Email = request.Email,
                DisplayName = request.DisplayName
            };

            var result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .GroupBy(e => FieldFor(e.Code))
                    .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());

                return Results.ValidationProblem(errors);
            }

            return Results.StatusCode(StatusCodes.Status201Created);
        });
    }

    // Identity error codes start with the thing they're about
    private static string FieldFor(string code) =>
        code.Contains("UserName") ? "Username" :
        code.Contains("Email") ? "Email" :
        code.Contains("Password") ? "Password" : "";
}