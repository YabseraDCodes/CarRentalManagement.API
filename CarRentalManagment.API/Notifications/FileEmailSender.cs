using System.Text;

namespace CarRentalManagement.API.Notifications;

public class FileEmailSender : IEmailSender
{
    private readonly string _outbox;

    public FileEmailSender(IWebHostEnvironment env)
    {
        _outbox = Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "outbox"));
        Directory.CreateDirectory(_outbox);
    }

    public async Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(message.To) || !message.To.Contains('@'))
        {
            return Result<string>.Fail("INVALID_EMAIL", "Recipient email address is invalid.", 400);
        }

        var safeTo = string.Concat(message.To.Where(c => char.IsLetterOrDigit(c) || c is '.' or '_' or '-' or '@'));
        var fileName = $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{safeTo}-{Guid.NewGuid():N}.eml";
        var path = Path.Combine(_outbox, fileName);

        await File.WriteAllTextAsync(path, RenderEml(message), Encoding.UTF8, ct);
        return Result<string>.Ok(Guid.NewGuid().ToString("N"));
    }

    private static string RenderEml(EmailMessage message)
    {
        var boundary = $"----=_CarRental_{Guid.NewGuid():N}";
        var cleanSubject = message.Subject.Replace("\r", string.Empty).Replace("\n", string.Empty);

        var sb = new StringBuilder();
        sb.AppendLine("From: CarRental Support <support@carrental.example.com>");
        sb.AppendLine($"To: {message.To}");
        sb.AppendLine($"Subject: {cleanSubject}");
        sb.AppendLine("MIME-Version: 1.0");
        sb.AppendLine($"Content-Type: multipart/alternative; boundary=\"{boundary}\"");
        sb.AppendLine();
        sb.AppendLine($"--{boundary}");
        sb.AppendLine("Content-Type: text/plain; charset=utf-8");
        sb.AppendLine();
        sb.AppendLine(message.TextBody);
        sb.AppendLine();
        sb.AppendLine($"--{boundary}");
        sb.AppendLine("Content-Type: text/html; charset=utf-8");
        sb.AppendLine();
        sb.AppendLine(message.HtmlBody);
        sb.AppendLine();
        sb.AppendLine($"--{boundary}--");

        return sb.ToString();
    }
}
