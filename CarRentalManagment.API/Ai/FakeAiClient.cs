namespace CarRentalManagement.API.Ai;

public class FakeAiClient : IAiClient
{
    public Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct = default)
    {
        var lower = text.ToLowerInvariant();

        var classification = lower switch
        {
            _ when lower.Contains("late") || lower.Contains("delay")
                => new Classification(ComplaintCategory.Late, 0.85),
            _ when lower.Contains("engine") || lower.Contains("brake") || lower.Contains("tire")
                => new Classification(ComplaintCategory.VehicleIssue, 0.85),
            _ when lower.Contains("bill") || lower.Contains("charge") || lower.Contains("price")
                => new Classification(ComplaintCategory.Billing, 0.85),
            _ when lower.Contains("dirty") || lower.Contains("clean") || lower.Contains("smell")
                => new Classification(ComplaintCategory.Cleanliness, 0.85),
            _ when lower.Contains("rude") || lower.Contains("staff") || lower.Contains("agent")
                => new Classification(ComplaintCategory.Staff, 0.85),
            _ => new Classification(ComplaintCategory.Other, 0.50)
        };

        return Task.FromResult(Result<Classification>.Ok(classification));
    }
}
