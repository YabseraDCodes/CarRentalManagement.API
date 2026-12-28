namespace CarRentalManagement.API.Notifications;

public class NotificationPreference
{
    private static readonly string[] AlwaysSend =
    [
        "RentConfirmed",
        "RentCancelled"
    ];

    public int UserId { get; init; }
    public string Kind { get; init; } = string.Empty;
    public bool Email { get; set; } = true;
    public bool Sms { get; set; } = true;

    public static bool IsTransactional(string kind)
        => AlwaysSend.Contains(kind, StringComparer.OrdinalIgnoreCase);
}
