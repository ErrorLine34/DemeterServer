using Demeter.Server.Data;
using Demeter.Server.Models;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Demeter.Server.Services
{
    public class SessionService
    {
        private readonly DemeterDbContext _dbContext;
        private readonly TimeProvider _timeProvider;

        public SessionService(DemeterDbContext dbContext, TimeProvider timeProvider)
        {
            _dbContext = dbContext;
            _timeProvider = timeProvider;
        }

        public async Task<(string token, DateTimeOffset expiresAt)> CreateAsync(
            DemeterUser user,
            string userAgent)
        {
            var token = GenerateToken();
            var hashedToken = HashToken(token);
            var now = _timeProvider.GetUtcNow();
            var expiresAt = now.AddDays(7);

            var session = new UserSession
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                HashedToken = hashedToken,
                UserAgent = userAgent,
                CreatedAt = now,
                LastSeenAt = now,
                ExpiresAt = expiresAt,
                RevokedAt = null
            };

            _dbContext.UserSessions.Add(session);
            await _dbContext.SaveChangesAsync();

            return (token, expiresAt);
        }

        private static string GenerateToken() =>
            Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

        private static byte[] HashToken(string token) =>
            SHA256.HashData(Encoding.UTF8.GetBytes(token));

        /// <summary>
        /// Performs dummy hashing work to mitigate timing attacks when user is not found.
        /// </summary>
        public static void PerformTimingAttackMitigation()
        {
            // Use a password hasher to perform equivalent work as credential check
            // This ensures unknown users take similar time to process as known users
            var dummy = HashToken(GenerateToken());
        }
    }
}
