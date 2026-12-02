using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Demeter.Server.Models;

namespace Demeter.Server.Data
{
    public class DemeterDbContext : IdentityDbContext<DemeterUser>, IDataProtectionKeyContext
    {
        public DemeterDbContext(DbContextOptions<DemeterDbContext> options) :
            base(options)
        { }

        public DbSet<UserSession> UserSessions { get; set; } = null!;
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<UserSession>(entity =>
            {
                entity.HasIndex(e => e.HashedToken).IsUnique();
                entity.HasIndex(e => e.UserId);
                entity.Property(e => e.UserAgent).HasMaxLength(UserSession.UserAgentMaxLength);
                entity.HasIndex(e => e.ExpiresAt);
            });

            builder.Entity<DemeterUser>(entity =>
            {
                entity.HasIndex(e => e.NormalizedEmail).IsUnique();
            });
        }
    }
}