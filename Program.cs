using Demeter.Server.Auth;
using Demeter.Server.Data;
using Demeter.Server.Endpoints;
using Demeter.Server.Models;
using Demeter.Server.Services;
using Demeter.Server.Services.Email;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Set ConnectionStrings:Default (user secrets or environment variable).");

builder.Services.AddDbContext<DemeterDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddValidation();
builder.Services.AddAuthorization();

builder.Services.AddAuthentication(SessionAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(
        SessionAuthenticationHandler.SchemeName, null);

builder.Services.AddIdentityCore<DemeterUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
    .AddEntityFrameworkStores<DemeterDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// Rate limiter for login and register
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // One policy for the endpoints that take credentials.
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<AccountEmails, AccountEmails>();
builder.Services.AddSingleton(TimeProvider.System);

// SMTP settings (host, login, sender) come from .secrets/EmailKeys.cs
builder.Services.AddEmailSender(builder.Environment);
builder.Services.AddHostedService<SessionCleanupService>();
builder.Services.AddDataProtection().PersistKeysToDbContext<DemeterDbContext>();

var app = builder.Build();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapWeatherEndpoints();
app.MapLoginEndpoint();
app.MapRegisterEndpoint();
app.MapLogoutEndpoints();
app.MapUserEndpoints();
app.MapSessionsEndpoint();
app.MapEmailEndpoints();

app.Run();