using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demeter.Server.Models
{
    public class UserSession
    {
        // Single source of truth for the stored user-agent length
        public const int UserAgentMaxLength = 256;

        [Key]
        public Guid Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public DemeterUser User { get; set; } = null!;

        [Required]
        public byte[] HashedToken { get; set; } = null!;

        [Required]
        public string UserAgent { get; set; } = null!;

        [Required]
        public DateTimeOffset CreatedAt { get; set; }

        [Required]
        public DateTimeOffset LastSeenAt { get; set; }

        [Required]
        public DateTimeOffset ExpiresAt { get; set; }

        public DateTimeOffset? RevokedAt { get; set; }
    }
}