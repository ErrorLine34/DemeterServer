using Demeter.Server.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Demeter.Server.Auth
{
    public class SessionAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        SessionService sessions) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {

        public const string SchemeName = "Session";
        public const string SessionIdClaim = "sid";

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var header = Request.Headers.Authorization.ToString();
            if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return AuthenticateResult.NoResult();

            var token = header["Bearer ".Length..].Trim();
            if (token.Length is 0 or > 64) // real tokens shoudl be 43 chars
                return AuthenticateResult.Fail("Invalid token length.");

            var session = await sessions.ValidateAsync(token, Context.RequestAborted);
            if (session is null)
                return AuthenticateResult.Fail("Invalid or expired session.");

            var identity = new ClaimsIdentity(
                [

                    new Claim(ClaimTypes.NameIdentifier, session.UserId),
                    new Claim(ClaimTypes.Name, session.User.UserName ?? ""),
                    new Claim(SessionIdClaim, session.Id.ToString()),
    
                ], SchemeName);

            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
            return AuthenticateResult.Success(ticket);

        }

    }
}
