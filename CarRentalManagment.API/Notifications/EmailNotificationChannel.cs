namespace CarRentalManagement.API.Notifications;

public class EmailNotificationChannel : INotificationChannel
{
    private readonly IEmailSender _emailSender;

    public EmailNotificationChannel(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public string Name => "email";

    public bool CanHandle(NotificationRecipient recipient)
        => !string.IsNullOrWhiteSpace(recipient.Email);

    public Task<Result<string>> SendAsync(NotificationMessage message, CancellationToken ct = default)
    {
        var email = new EmailMessage(
            message.Recipient.Email!,
            message.Subject,
            message.HtmlBody,
            message.TextBody);

        return _emailSender.SendAsync(email, ct);
    }
}
