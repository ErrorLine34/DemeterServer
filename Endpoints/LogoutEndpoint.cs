using Demeter.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demeter.Server.Endpoints
{
    public static class Logout
    {

        public static void MapLogoutEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/logout", async (SignInManager<IdentityUser> signInManager,
                [FromBody] object empty) =>
                        {
                            if (empty != null)
                            {
                                await signInManager.SignOutAsync();
                                return Results.Ok();
                            }
                            return Results.Unauthorized();
                        })
            .RequireAuthorization();
        }

        public static void MapLogoutAllEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/logoutall", async (SignInManager<IdentityUser> signInManager,
                [FromBody] object empty) =>
                        {
                            if (empty != null)
                            {
                                await signInManager.SignOutAsync();
                                return Results.Ok();
                            }
                            return Results.Unauthorized();
                        })
            .RequireAuthorization();
        }

    }
}
