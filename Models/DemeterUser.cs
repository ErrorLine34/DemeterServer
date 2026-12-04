using Microsoft.AspNetCore.Identity;

namespace Demeter.Server.Models
{
    public class DemeterUser : IdentityUser<Guid>
    {
        public String? DisplayName { get; set; }
    }
}
