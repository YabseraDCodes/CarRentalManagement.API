namespace CarRentalManagement.API.Notifications;

public record NotificationRecipient(
    int UserId,
    string FullName,
    string? Email,
    string? PhoneNumber);

public record NotificationMessage(
    string IdempotencyKey,
    string Kind,
    NotificationRecipient Recipient,
    string Subject,
    string HtmlBody,
    string TextBody,
    string SmsBody);

public interface INotificationChannel
{
    string Name { get; }
    bool CanHandle(NotificationRecipient recipient);
    Task<Result<string>> SendAsync(NotificationMessage message, CancellationToken ct = default);
}
