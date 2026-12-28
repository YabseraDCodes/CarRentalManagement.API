namespace CarRentalManagement.API.Notifications;

public static class Formatting
{
    public static string FormatEtb(decimal amount) => $"{amount:N2} ETB";

    public static DateTime ToAddisTime(DateTime utcTime)
    {
        var utc = utcTime.Kind == DateTimeKind.Utc
            ? utcTime
            : DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);

        var tz = TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");
        return TimeZoneInfo.ConvertTimeFromUtc(utc, tz);
    }

    public static string FormatAddisDateTime(DateTime utcTime)
    {
        var local = ToAddisTime(utcTime);
        return local.ToString("HH:mm, d MMMM yyyy");
    }

    public static string FormatRentReference(DateTime utcTime, int rentId)
    {
        var local = ToAddisTime(utcTime);
        return $"CR-{local:yyyy}-{rentId:D4}";
    }
}
