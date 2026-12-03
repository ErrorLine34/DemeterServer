using Demeter.Server.Models;
using Microsoft.AspNetCore.Identity;

namespace Demeter.Server.Endpoints
{
    public static class AuthenticationEndpoints
    {
        public static void MapAuthenticationEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/auth/callback", HandleCallBackTokens);
            app.MapPost("/auth/refresh", RefreshToken);
        }

        private static async Task<IResult> HandleCallBackTokens(HttpContext context, UserManager<DemeterUser> userManager, SignInManager<DemeterUser> signInManager)
        {
            var result = await signInManager.GetExternalLoginInfoAsync();
            if (result is null) return Results.BadRequest("External login info not found.");
            var user = await userManager.FindByLoginAsync(result.LoginProvider, result.ProviderKey);
            if (user is null) return Results.Unauthorized();
            await signInManager.SignInAsync(user, isPersistent: false);
            return Results.Ok(new { message = "Successfully signed in." });
        }

        private static async Task<IResult> RefreshToken(HttpContext context, UserManager<DemeterUser> userManager, SignInManager<DemeterUser> signInManager)
        {
            var user = await userManager.GetUserAsync(context.User);
            if (user is null) return Results.Unauthorized();
            await signInManager.RefreshSignInAsync(user);
            return Results.Ok(new { message = "Successfully refreshed sign-in." });
        }
    }
}
