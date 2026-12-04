using Demeter.Server.Auth;
using Demeter.Server.Services;
using System.Security.Claims;

namespace Demeter.Server.Endpoints
{
    public static class SessionsEndpoints
    {

        public static void MapSessionsEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/sessions", GetSessions).RequireAuthorization();
            app.MapDelete("/sessions/{sessionId}", RevokeSession).RequireAuthorization();
        }

        private static async Task<IResult> GetSessions(
            ClaimsPrincipal principal,
            SessionService sessions,
            HttpContext httpContext,
            ILogger<SessionService> logger)
        {
            var userId = principal.GetUserId();
            if (userId is null)
            {
                logger.LogError("GetSessions called without a user id claim.");
                return Results.Problem("Session information is missing.", statusCode: 500);
            }
            var userSessions = await sessions.ListAsync(userId.Value, httpContext.RequestAborted);
            return Results.Ok(userSessions);
        }

        private static async Task<IResult> RevokeSession(
            ClaimsPrincipal principal,
            SessionService sessions,
            ILogger<SessionService> logger,
            Guid sessionId)
        {
            var userId = principal.GetUserId();
            if (userId is null)
            {
                logger.LogError("RevokeSession called without a user id claim.");
                return Results.Problem("Session information is missing.", statusCode: 500);
            }
            var revoked = await sessions.RevokeAsync(sessionId, userId.Value);
            if (!revoked)
                logger.LogWarning("RevokeSession: session {SessionId} was already revoked or not found.", sessionId);
            return Results.NoContent();
        }
    }
}
