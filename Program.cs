using Demeter.Server.Data;
using Demeter.Server.Endpoints;
using Demeter.Server.Models;
using Demeter.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Set ConnectionStrings:Default (user secrets or environment variable).");

builder.Services.AddDbContext<DemeterDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddValidation();
builder.Services.AddAuthorization();

builder.Services.AddIdentityCore<DemeterUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
    .AddEntityFrameworkStores<DemeterDbContext>()
    .AddSignInManager();

builder.Services.AddScoped<SessionService>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapWeatherEndpoints();
app.MapLoginEndpoint();
app.MapRegisterEndpoint();
app.MapLogoutAllEndpoint();
app.MapLogoutEndpoints();
app.MapUserEndpoints();

app.Run();