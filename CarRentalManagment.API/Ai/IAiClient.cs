namespace CarRentalManagement.API.Ai;

public record Classification(ComplaintCategory Category, double Confidence);

public interface IAiClient
{
    Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct = default);
}
