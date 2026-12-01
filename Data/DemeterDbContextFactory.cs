using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Demeter.Server.secrets;

namespace Demeter.Server.Data
{
    public class DemeterDbContextFactory : IDesignTimeDbContextFactory<DemeterDbContext>
    {
        public DemeterDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DemeterDbContext>();

            // Dev build uses local secrets.json connection string
            if (Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") == "Development")
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile(".secrets/secrets.json", optional: false)
                    .Build();
                optionsBuilder.UseNpgsql(config.GetConnectionString("DefaultConnection"));
            }
            else
                optionsBuilder.UseNpgsql(DbKeys.DATABASE_URL);
            return new DemeterDbContext(optionsBuilder.Options);
        }   
    }
}
