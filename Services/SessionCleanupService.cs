using Microsoft.Extensions.Hosting;

namespace Demeter.Server.Services
{
    public class SessionCleanupService(IServiceScopeFactory serviceScopeFactory, ILogger<SessionCleanupService> logger) : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
        private readonly ILogger<SessionCleanupService> _logger = logger;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var sessionService = scope.ServiceProvider.GetRequiredService<SessionService>();
                        await sessionService.CleanupExpiredSessionsAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while cleaning up expired sessions.");
                }
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}
