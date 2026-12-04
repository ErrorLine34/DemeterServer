using Demeter.Server.Models;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Demeter.Server.Data
{
    public class DemeterDbContext : IdentityDbContext<DemeterUser, IdentityRole<Guid>, Guid>, IDataProtectionKeyContext
    {
        public DemeterDbContext(DbContextOptions<DemeterDbContext> options) :
            base(options)
        { }

        public DbSet<UserSession> UserSessions { get; set; } = null!;
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;
        public DbSet<Recipe> Recipes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<Recipe>(entity =>
            {
                entity.HasKey(r => r.RecipeId);
                entity.HasIndex(r => r.AuthorId);
                entity.HasIndex(r => r.LineageId);

                entity.HasOne<DemeterUser>().WithMany()
                    .HasForeignKey(r => r.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(r => r.Version).HasConversion(
                    v => v.ToString(),
                    s => Version.Parse(s));

                entity.OwnsMany(r => r.Ingredients, i =>
                {
                    i.ToJson();
                    i.OwnsOne(x => x.Measure);
                });

                entity.OwnsMany(r => r.Steps, s =>
                {
                    s.ToJson();
                    s.Property(x => x.TemperatureUnit).HasConversion<string>();
                });

                entity.OwnsOne(r => r.Yield, y =>
                {
                    y.ToJson();
                    y.Property(x => x.Kind).HasConversion<string>();
                    y.OwnsOne(x => x.Measure);
                });

                entity.HasMany(r => r.Dependencies).WithOne()
                    .HasForeignKey(d => d.DependentRecipeId);
            });


            builder.Entity<RecipeDependency>(entity =>
            {
                entity.OwnsOne(d => d.Measure);

                entity.HasOne<Recipe>().WithMany()
                    .HasForeignKey(d => d.RequiredRecipeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}