using Demeter.Server.Data;
using Demeter.Server.Endpoints;
using Demeter.Server.secrets;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Local dev connection string lives in .secret/secrets.json (gitignored)
builder.Configuration.AddJsonFile(".secret/secrets.json", optional: true, reloadOnChange: true);

// Development: local database from secrets.json
// Otherwise: Neon pooled connection from .secrets/dbKeys.cs
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<DemeterDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
}
else
{
    builder.Services.AddDbContext<DemeterDbContext>(options =>
        options.UseNpgsql(DbKeys.DATABASE_URL_POOLED));
}

builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<DemeterDbContext>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapIdentityApi<IdentityUser>();
app.MapWeatherEndpoints();

app.Run();