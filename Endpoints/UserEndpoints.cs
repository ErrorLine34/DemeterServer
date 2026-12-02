using Demeter.Server.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using static Demeter.Server.Contracts.UserDtos;

namespace Demeter.Server.Endpoints
{
    public static class UserEndpoints
    {
        public static void MapUserEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/me", async (ClaimsPrincipal principal, UserManager<DemeterUser> userManager) =>
            {
                var user = await userManager.GetUserAsync(principal);
                if (user is null) return Results.Unauthorized();

                return Results.Ok(
                    new UserProfileResponse(
                        user.UserName,
                        user.DisplayName
                     )
                );
            })
                .RequireAuthorization()
                .WithName("GetCurrentUser");
        }
    }
}