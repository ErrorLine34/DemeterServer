using Microsoft.AspNetCore.Identity;

namespace Demeter.Server.Models
{
    public class DemeterUser : IdentityUser
    {
        public String? DisplayName { get; set; }
    }
}
