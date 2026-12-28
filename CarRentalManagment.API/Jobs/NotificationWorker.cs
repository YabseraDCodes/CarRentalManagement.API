using CarRentalManagement.API.Notifications;

namespace CarRentalManagement.API.Jobs;

public class NotificationWorker : BackgroundService
{
    private readonly NotificationQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationWorker> _logger;

    public NotificationWorker(
        NotificationQueue queue,
        IServiceScopeFactory scopeFactory,
        ILogger<NotificationWorker> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var evt in _queue.ReadAllAsync(stoppingToken))
            {
                if (stoppingToken.IsCancellationRequested)
                    break;

                try
                {
                    await HandleAsync(evt, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Notification job failed for RentId {RentId}", evt.RentId);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal shutdown
        }
        finally
        {
            var remaining = _queue.ApproximateCount;
            if (remaining > 0)
            {
                _logger.LogWarning("NotificationWorker shutting down with {Count} unprocessed jobs.", remaining);
            }
        }
    }

    private async Task HandleAsync(RentCreatedEvent evt, CancellationToken ct)
    {
        // Create one scope per job and dispose it when the job finishes
        using var scope = _scopeFactory.CreateScope();
        var handlers = scope.ServiceProvider.GetServices<IRentCreatedHandler>();

        foreach (var handler in handlers)
        {
            await handler.HandleAsync(evt, ct);
        }
    }
}
