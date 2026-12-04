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

        // "true" when the user has confirmed their email. The "ConfirmedEmail" policy checks this claim.
        public const string EmailVerifiedClaim = "email_verified";

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var header = Request.Headers.Authorization.ToString();
            if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return AuthenticateResult.NoResult();

            var token = header["Bearer ".Length..].Trim();
            if (token.Length is not 43) // a real token is always 43 characters
                return AuthenticateResult.Fail("Invalid token length.");

            var session = await sessions.ValidateAsync(token, Context.RequestAborted);
            if (session is null)
                return AuthenticateResult.Fail("Invalid or expired session.");

            var identity = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, session.UserId.ToString()),
                    new Claim(ClaimTypes.Name, session.User.UserName ?? ""),
                    new Claim(SessionIdClaim, session.Id.ToString()),

                    // Read from the database on every request, so confirming an email works immediately.
                    new Claim(EmailVerifiedClaim, session.User.EmailConfirmed ? "true" : "false"),
                ], SchemeName);

            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
            return AuthenticateResult.Success(ticket);
        }
    }
}