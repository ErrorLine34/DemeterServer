using Microsoft.AspNetCore.Identity;

namespace Demeter.Server.Models
{
    public class DemeterUser : IdentityUser
    {
        public required String Username { get; set; }
        public String? DisplayName { get; set; }
    }
}
