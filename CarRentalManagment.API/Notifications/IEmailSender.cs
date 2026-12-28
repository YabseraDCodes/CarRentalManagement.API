namespace CarRentalManagement.API.Notifications;

public record EmailMessage(
    string To,
    string Subject,
    string HtmlBody,
    string TextBody);

public interface IEmailSender
{
    Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct = default);
}
