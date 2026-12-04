using Demeter.Server.Auth;
using Demeter.Server.Services;
using System.Security.Claims;

namespace Demeter.Server.Endpoints
{
    public static class LogoutEndpoints
    {
        public static void MapLogoutEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/logout", LogoutThisDevice).RequireAuthorization();
            app.MapPost("/logout-all", LogoutEverywhere).RequireAuthorization();
        }

        // Ends only the session this request is using.
        private static async Task<IResult> LogoutThisDevice(
            ClaimsPrincipal principal,
            SessionService sessions,
            ILogger<SessionService> logger)
        {
            var userId = principal.GetUserId();
            var sessionId = principal.GetSessionId();

            if (userId is null || sessionId is null)
            {
                // The auth handler always sets both claims, so this means a bug, not a user mistake.
                logger.LogError("Logout called without user id or session id claims.");
                return Results.Problem("Session information is missing.", statusCode: 500);
            }

            var revoked = await sessions.RevokeAsync(sessionId.Value, userId.Value);

            if (!revoked)
                logger.LogWarning("Logout: session {SessionId} was already revoked or not found.", sessionId);

            return Results.NoContent();
        }

        // Ends every session the user has, on all devices.
        private static async Task<IResult> LogoutEverywhere(
            ClaimsPrincipal principal,
            SessionService sessions,
            ILogger<SessionService> logger)
        {
            var userId = principal.GetUserId();

            if (userId is null)
            {
                logger.LogError("Logout-all called without a user id claim.");
                return Results.Problem("Session information is missing.", statusCode: 500);
            }

            var count = await sessions.RevokeAllAsync(userId.Value);
            logger.LogInformation("Logout-all: revoked {Count} sessions for user {UserId}.", count, userId);

            return Results.NoContent();
        }
    }
}
