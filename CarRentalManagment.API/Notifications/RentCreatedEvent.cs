namespace CarRentalManagement.API.Notifications;

public record RentCreatedEvent(
    int RentId,
    int RenterId,
    string RenterName,
    string RenterPhone,
    decimal TotalPrice,
    DateTime CreatedAtUtc);

public interface IRentCreatedHandler
{
    Task HandleAsync(RentCreatedEvent evt, CancellationToken ct = default);
}

public class RentCreatedNotificationHandler : IRentCreatedHandler
{
    private readonly NotificationDispatcher _dispatcher;
    private readonly TemplateRenderer _templates;
    private readonly IRenterService _renters;

    public RentCreatedNotificationHandler(
        NotificationDispatcher dispatcher,
        TemplateRenderer templates,
        IRenterService renters)
    {
        _dispatcher = dispatcher;
        _templates = templates;
        _renters = renters;
    }

    public async Task HandleAsync(RentCreatedEvent evt, CancellationToken ct = default)
    {
        var renter = _renters.GetById(evt.RenterId);
        // Never send to real customer inboxes in development; use example.com
        var safeEmail = renter is not null
            ? $"renter-{renter.Id}@example.com"
            : $"renter-{evt.RenterId}@example.com";

        var rentRef = Formatting.FormatRentReference(evt.CreatedAtUtc, evt.RentId);
        var totalEtb = Formatting.FormatEtb(evt.TotalPrice);
        var bookedAt = Formatting.FormatAddisDateTime(evt.CreatedAtUtc);

        var (htmlBody, textBody) = await _templates.RenderAsync(
            "rent-confirmed",
            "en",
            new Dictionary<string, string>
            {
                ["RenterName"] = evt.RenterName,
                ["RentRef"] = rentRef,
                ["TotalEtb"] = totalEtb,
                ["BookedAt"] = bookedAt
            },
            ct);

        var smsBody = $"CarRental: booking {rentRef} confirmed. Total {totalEtb}. Booked {bookedAt}.";

        var message = new NotificationMessage(
            IdempotencyKey: $"rent-confirmed-{evt.RentId}",
            Kind: "RentConfirmed",
            Recipient: new NotificationRecipient(evt.RenterId, evt.RenterName, safeEmail, evt.RenterPhone),
            // Keep subject generic (no name, amount, or location)
            Subject: "CarRental: Booking Confirmation",
            HtmlBody: htmlBody,
            TextBody: textBody,
            SmsBody: smsBody);

        await _dispatcher.DispatchAsync(message, ct: ct);
    }
}
