namespace CarRentalManagement.API.Notifications;

public record DeadLetterNotification(
    string IdempotencyKey,
    string Channel,
    string ErrorCode,
    string ErrorMessage,
    DateTime FailedAtUtc);

public class NotificationDispatcher
{
    private const int MaxAttempts = 5;

    private static readonly HashSet<string> SentKeys = new();
    private static readonly List<DeadLetterNotification> DeadLetters = new();
    private static readonly object Lock = new();

    private readonly IEnumerable<INotificationChannel> _channels;
    private readonly ILogger<NotificationDispatcher> _logger;

    public NotificationDispatcher(
        IEnumerable<INotificationChannel> channels,
        ILogger<NotificationDispatcher> logger)
    {
        _channels = channels;
        _logger = logger;
    }

    public async Task DispatchAsync(
        NotificationMessage message,
        NotificationPreference? preference = null,
        CancellationToken ct = default)
    {
        var isTransactional = NotificationPreference.IsTransactional(message.Kind);

        foreach (var channel in _channels)
        {
            if (!channel.CanHandle(message.Recipient))
                continue;

            if (!isTransactional && preference is not null && !IsChannelAllowed(channel.Name, preference))
                continue;

            var channelKey = $"{message.IdempotencyKey}:{channel.Name}";
            lock (Lock)
            {
                if (SentKeys.Contains(channelKey))
                {
                    _logger.LogInformation("Skipping duplicate notification {Key}", channelKey);
                    continue;
                }
            }

            await SendWithRetryAsync(channel, message, channelKey, ct);
        }
    }

    private async Task SendWithRetryAsync(
        INotificationChannel channel,
        NotificationMessage message,
        string channelKey,
        CancellationToken ct)
    {
        Result<string>? lastResult = null;

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            lastResult = await channel.SendAsync(message, ct);
            if (lastResult.IsSuccess)
            {
                lock (Lock)
                {
                    SentKeys.Add(channelKey);
                }

                _logger.LogInformation(
                    "Sent {Kind} via {Channel} (messageId={MessageId})",
                    message.Kind,
                    channel.Name,
                    lastResult.Value);
                return;
            }

            // Do not retry permanent client/config failures (400, 401)
            if (lastResult.Error?.Status is 400 or 401)
                break;

            if (attempt < MaxAttempts)
            {
                var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));
                await Task.Delay(delay, ct);
            }
        }

        lock (Lock)
        {
            DeadLetters.Add(new DeadLetterNotification(
                channelKey,
                channel.Name,
                lastResult?.Error?.Code ?? "SEND_FAILED",
                lastResult?.Error?.Message ?? "Notification failed after retries.",
                DateTime.UtcNow));
        }

        _logger.LogWarning(
            "Moved {Key} to dead-letter after {Attempts} attempts",
            channelKey,
            MaxAttempts);
    }

    private static bool IsChannelAllowed(string channelName, NotificationPreference preference)
        => channelName switch
        {
            "email" => preference.Email,
            "sms" => preference.Sms,
            _ => true
        };
}
