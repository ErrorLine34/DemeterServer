using Demeter.Server.Data;
using Demeter.Server.Models;
using Microsoft.EntityFrameworkCore;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Demeter.Server.Services
{
    public class SessionService
    {

        public sealed record SessionInfo(Guid Id, string UserAgent, DateTimeOffset CreatedAt, DateTimeOffset LastSeenAt);
        private readonly DemeterDbContext _dbContext;
        private readonly TimeProvider _timeProvider;

        private static readonly TimeSpan AbsoluteLifetime = TimeSpan.FromDays(30);
        private static readonly TimeSpan IdleTimeout = TimeSpan.FromDays(7);
        private static readonly TimeSpan LastSeenGranularity = TimeSpan.FromMinutes(5);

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
            var expiresAt = now.Add(AbsoluteLifetime);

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

        public async Task<UserSession?> ValidateAsync(string token, CancellationToken ct = default)
        {
            var hashedToken = HashToken(token);
            var now = _timeProvider.GetUtcNow();

            var session = await _dbContext.UserSessions
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.HashedToken == hashedToken, ct);

            if (session is null
                || session.RevokedAt is not null
                || session.ExpiresAt <= now
                || now - session.LastSeenAt > IdleTimeout)
            {
                return null;
            }

            // Only write when the timestamp is stale, so most requests do no write.
            if (now - session.LastSeenAt > LastSeenGranularity)
            {
                session.LastSeenAt = now;
                await _dbContext.SaveChangesAsync(ct);
            }

            return session;
        }

        public async Task<bool> RevokeAsync(Guid sessionId, string userId, CancellationToken ct = default)
        {
            var now = _timeProvider.GetUtcNow();
            var rows = await _dbContext.UserSessions
                .Where(s => s.Id == sessionId && s.UserId == userId && s.RevokedAt == null)
                .ExecuteUpdateAsync(u => u.SetProperty(s => s.RevokedAt, now), ct);
            return rows > 0;
        }

        public async Task<int> RevokeAllAsync(string userId, Guid? exceptSessionId = null, CancellationToken ct = default)
        {
            var now = _timeProvider.GetUtcNow();
            return await _dbContext.UserSessions
                .Where(s => s.UserId == userId && s.RevokedAt == null && s.Id != exceptSessionId)
                .ExecuteUpdateAsync(u => u.SetProperty(s => s.RevokedAt, now), ct);
        }

        public async Task<List<SessionInfo>> ListAsync(string userId, CancellationToken ct = default)
        {
            var now = _timeProvider.GetUtcNow();
            return await _dbContext.UserSessions
                .AsNoTracking()
                .Where(s => s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > now)
                .OrderByDescending(s => s.LastSeenAt)
                .Select(s => new SessionInfo(s.Id, s.UserAgent, s.CreatedAt, s.LastSeenAt))
                .ToListAsync(ct);
        }

        private static string GenerateToken() =>
            Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

        private static byte[] HashToken(string token) =>
            SHA256.HashData(Encoding.UTF8.GetBytes(token));
    }
}
