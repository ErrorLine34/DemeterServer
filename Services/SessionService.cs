using Demeter.Server.Data;
using Demeter.Server.Models;
using Microsoft.EntityFrameworkCore;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Demeter.Server.Services;

public sealed record SessionInfo(
    Guid Id,
    string UserAgent,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastSeenAt);

public class SessionService(DemeterDbContext dbContext, TimeProvider timeProvider)
{
    private static readonly TimeSpan AbsoluteLifetime = TimeSpan.FromDays(30);
    private static readonly TimeSpan IdleTimeout = TimeSpan.FromDays(7);
    private static readonly TimeSpan LastSeenGranularity = TimeSpan.FromMinutes(5);

    private const int TokenSizeInBytes = 32;

    public async Task<(string token, DateTimeOffset expiresAt)> CreateAsync(
        DemeterUser user,
        string userAgent,
        CancellationToken ct = default)
    {
        var token = GenerateToken();
        var now = timeProvider.GetUtcNow();
        var expiresAt = now + AbsoluteLifetime;

        dbContext.UserSessions.Add(new UserSession
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            HashedToken = HashToken(token),
            UserAgent = userAgent,
            CreatedAt = now,
            LastSeenAt = now,
            ExpiresAt = expiresAt,
            RevokedAt = null
        });

        await dbContext.SaveChangesAsync(ct);

        return (token, expiresAt);
    }

    public async Task<UserSession?> ValidateAsync(string token, CancellationToken ct = default)
    {
        var hashedToken = HashToken(token);
        var now = timeProvider.GetUtcNow();

        var session = await dbContext.UserSessions
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.HashedToken == hashedToken, ct);

        if (session is null || !IsUsable(session, now))
            return null;

        await RefreshLastSeenAsync(session, now, ct);
        return session;
    }

    private static bool IsUsable(UserSession session, DateTimeOffset now) =>
        session.RevokedAt is null
        && session.ExpiresAt > now
        && now - session.LastSeenAt <= IdleTimeout;

    // Only write when the timestamp is stale, so most requests do no write.
    private async Task RefreshLastSeenAsync(UserSession session, DateTimeOffset now, CancellationToken ct)
    {
        if (now - session.LastSeenAt <= LastSeenGranularity)
            return;

        session.LastSeenAt = now;
        await dbContext.SaveChangesAsync(ct);
    }
    public async Task<bool> RevokeAsync(Guid sessionId, string userId, CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow();

        var rowsAffected = await dbContext.UserSessions
            .Where(s => s.Id == sessionId && s.UserId == userId && s.RevokedAt == null)
            .ExecuteUpdateAsync(u => u.SetProperty(s => s.RevokedAt, now), ct);

        return rowsAffected > 0;
    }

    public async Task<int> RevokeAllAsync(
        string userId,
        Guid? exceptSessionId = null,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow();

        return await dbContext.UserSessions
            .Where(s => s.UserId == userId && s.RevokedAt == null && s.Id != exceptSessionId)
            .ExecuteUpdateAsync(u => u.SetProperty(s => s.RevokedAt, now), ct);
    }

    public async Task<List<SessionInfo>> ListAsync(string userId, CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow();

        return await dbContext.UserSessions
            .AsNoTracking()
            .Where(s => s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > now && s.LastSeenAt > now - IdleTimeout)
            .OrderByDescending(s => s.LastSeenAt)
            .Select(s => new SessionInfo(s.Id, s.UserAgent, s.CreatedAt, s.LastSeenAt))
            .ToListAsync(ct);
    }

    public async Task CleanupExpiredSessionsAsync(CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow();

        await dbContext.UserSessions
            .Where(s => s.ExpiresAt <= now || s.RevokedAt != null)
            .ExecuteDeleteAsync(ct);
    }

    private static string GenerateToken() =>
        Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenSizeInBytes));

    private static byte[] HashToken(string token) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(token));
}