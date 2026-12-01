using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demeter.Server.Data
{
    public class DemeterDbContext : IdentityDbContext<IdentityUser>
    {
        public DemeterDbContext(DbContextOptions<DemeterDbContext> options) :
            base(options)
        { }
    }
}
