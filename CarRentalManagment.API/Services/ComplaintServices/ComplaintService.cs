using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using CarRentalManagement.API.Ai;
using Microsoft.Extensions.Caching.Memory;

namespace CarRentalManagement.API.Services.Complaints;

public class ComplaintService : IComplaintService
{
    private static readonly Regex EthiopianPhoneRegex =
        new(@"(?:\+251|0)(?:9|7)\d{8}", RegexOptions.Compiled);

    private static readonly List<Complaint> _complaints = new();
    private static int _nextId = 1;

    private readonly IAiClient _ai;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ComplaintService> _logger;

    public ComplaintService(
        IAiClient ai,
        IMemoryCache cache,
        ILogger<ComplaintService> logger)
    {
        _ai = ai;
        _cache = cache;
        _logger = logger;
    }

    public List<Complaint> GetByRentId(int rentId)
        => _complaints.Where(c => c.RentId == rentId).ToList();

    public async Task<Complaint> CreateAndClassifyAsync(
        int rentId,
        int renterId,
        string text,
        CancellationToken ct = default)
    {
        // Store immediately as unclassified so customer input is never lost
        var complaint = new Complaint
        {
            Id = _nextId++,
            RentId = rentId,
            RenterId = renterId,
            Text = text,
            Category = ComplaintCategory.Other,
            IsClassified = false,
            CreatedAtUtc = DateTime.UtcNow
        };
        _complaints.Add(complaint);

        // Strip phone numbers before sending text outside
        var sanitized = EthiopianPhoneRegex.Replace(text, "[phone]");
        var cacheKey = $"ai:complaint:{Sha256Hex(sanitized)}";

        if (_cache.TryGetValue(cacheKey, out Classification? hit) && hit is not null)
        {
            complaint.Category = hit.Category;
            complaint.Confidence = hit.Confidence;
            complaint.IsClassified = true;
            return complaint;
        }

        try
        {
            var result = await _ai.ClassifyComplaintAsync(sanitized, ct);
            if (result.IsSuccess && result.Value is not null)
            {
                complaint.Category = result.Value.Category;
                complaint.Confidence = result.Value.Confidence;
                complaint.IsClassified = true;
                _cache.Set(cacheKey, result.Value, TimeSpan.FromHours(24));
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Degrade gracefully: keep complaint in Other queue
            _logger.LogWarning(ex, "Complaint classification failed for ComplaintId {Id}; routed to Other.", complaint.Id);
        }

        return complaint;
    }

    private static string Sha256Hex(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
