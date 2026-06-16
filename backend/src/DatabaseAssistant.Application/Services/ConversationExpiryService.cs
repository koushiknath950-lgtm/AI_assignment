using DatabaseAssistant.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DatabaseAssistant.Application.Services;

public class ConversationExpiryService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ConversationExpiryService> _logger;
    private static readonly TimeSpan _interval = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan _ttl = TimeSpan.FromHours(24);

    public ConversationExpiryService(IServiceScopeFactory scopeFactory, ILogger<ConversationExpiryService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(_interval, stoppingToken);

                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<IConversationRepository>();
                var threshold = DateTimeOffset.UtcNow - _ttl;
                await repo.MarkExpiredAsync(threshold, stoppingToken);
                _logger.LogInformation("Conversation expiry sweep complete (threshold: {Threshold})", threshold);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during conversation expiry sweep");
            }
        }
    }
}
