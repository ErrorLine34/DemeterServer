using System.Security.Claims;

namespace Demeter.Server.Auth
{

    public static class ClaimsPrincipalExtensions
    {
        // Returns the logged-in user's id, or null if the claim is missing.
        public static Guid? GetUserId(this ClaimsPrincipal principal)
        {
            var raw = principal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (Guid.TryParse(raw, out var userId))
                return userId;

            return null;
        }

        // Returns the id of the session this request came from, or null if missing or malformed.
        public static Guid? GetSessionId(this ClaimsPrincipal principal)
        {
            var raw = principal.FindFirstValue(SessionAuthenticationHandler.SessionIdClaim);

            if (Guid.TryParse(raw, out var sessionId))
                return sessionId;

            return null;
        }
    }

}