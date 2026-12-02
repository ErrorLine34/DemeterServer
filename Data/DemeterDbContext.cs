using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Demeter.Server.Models;

namespace Demeter.Server.Data
{
    public class DemeterDbContext : IdentityDbContext<DemeterUser>
    {
        public DemeterDbContext(DbContextOptions<DemeterDbContext> options) :
            base(options)
        { }

        public DbSet<UserSession> UserSessions { get; set; } = null!;
    }
}
