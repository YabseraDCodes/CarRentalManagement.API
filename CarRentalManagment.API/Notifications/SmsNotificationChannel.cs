namespace CarRentalManagement.API.Notifications;

public class SmsNotificationChannel : INotificationChannel
{
    private readonly ILogger<SmsNotificationChannel> _logger;

    public SmsNotificationChannel(ILogger<SmsNotificationChannel> logger)
    {
        _logger = logger;
    }

    public string Name => "sms";

    public bool CanHandle(NotificationRecipient recipient)
        => !string.IsNullOrWhiteSpace(recipient.PhoneNumber);

    public Task<Result<string>> SendAsync(NotificationMessage message, CancellationToken ct = default)
    {
        var normalized = NormalizeEthiopianPhone(message.Recipient.PhoneNumber!);
        if (normalized is null)
        {
            return Task.FromResult(Result<string>.Fail("INVALID_PHONE", "Invalid Ethiopian phone number.", 400));
        }

        // Development stub: log metadata without personal message body
        _logger.LogInformation(
            "SMS queued for user {UserId} (length {Length} chars)",
            message.Recipient.UserId,
            message.SmsBody.Length);

        return Task.FromResult(Result<string>.Ok(Guid.NewGuid().ToString("N")));
    }

    private static string? NormalizeEthiopianPhone(string phone)
    {
        var trimmed = phone.Trim();
        if (trimmed.StartsWith("+251") && trimmed.Length == 13)
            return trimmed;

        if (trimmed.StartsWith('0') && trimmed.Length == 10)
            return "+251" + trimmed[1..];

        return null;
    }
}
