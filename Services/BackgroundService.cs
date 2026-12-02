using Microsoft.Extensions.Logging;

namespace Demeter.Server.Services
{
    public class SessionCleanupStartupService
    {
        /// <summary>
        /// Runs a background task that periodically cleans up expired sessions from the database.
        /// </summary>

        private readonly SessionService _sessionService;
        private readonly ILogger<SessionCleanupStartupService> _logger;

        public SessionCleanupStartupService(SessionService sessionService, ILogger<SessionCleanupStartupService> logger)
        {
            _sessionService = sessionService;
            _logger = logger;
        }

        public async Task StartCleanupAsync(CancellationToken cancellationToken)
        {
            await CleanupExpiredSessionsAsync(cancellationToken);
        }

        private async Task CleanupExpiredSessionsAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await _sessionService.CleanupExpiredSessionsAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while cleaning up expired sessions.");
                }
                // Wait for a specified interval before the next cleanup
                await Task.Delay(TimeSpan.FromHours(1), cancellationToken);
            }
        }
    }
}
