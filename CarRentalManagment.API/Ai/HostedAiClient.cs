using System.Text.Json;

namespace CarRentalManagement.API.Ai;

public class HostedAiClient : IAiClient
{
    private const string SystemPrompt = """
        You classify customer complaints for a car rental service in Addis Ababa.
        Reply with JSON only, no prose:
        { "category": "...", "confidence": 0.0 }
        category must be exactly one of:
        Late, VehicleIssue, Billing, Staff, Cleanliness, Other
        If unsure, use Other with low confidence.
        """;

    private readonly HttpClient _http;
    private readonly ILogger<HostedAiClient> _logger;

    public HostedAiClient(HttpClient http, ILogger<HostedAiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct = default)
    {
        var request = new
        {
            model = "small-fast-model",
            temperature = 0,
            max_tokens = 60,
            messages = new object[]
            {
                new { role = "system", content = SystemPrompt },
                new { role = "user", content = $"<complaint>\n{text}\n</complaint>" }
            }
        };

        using var res = await _http.PostAsJsonAsync("/v1/chat/completions", request, ct);
        if (!res.IsSuccessStatusCode)
        {
            _logger.LogWarning("AI provider returned {StatusCode}", (int)res.StatusCode);
            return Result<Classification>.Fail("AI_PROVIDER_ERROR", "AI provider unavailable.", 502);
        }

        var body = await res.Content.ReadFromJsonAsync<ChatResponse>(ct);
        var raw = body?.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;

        // 1. Strip markdown code fence if the model included one
        var json = ExtractJsonBlock(raw);

        // 2. Parse JSON safely
        if (!TryDeserialize<AiClassification>(json, out var parsed) || parsed is null)
        {
            return Result<Classification>.Fail("AI_UNPARSEABLE", "Could not read the AI response.", 502);
        }

        // 3. Coerce unknown category to Other
        if (!Enum.TryParse<ComplaintCategory>(parsed.Category, ignoreCase: true, out var cat))
        {
            cat = ComplaintCategory.Other;
        }

        // 4. Clamp confidence into [0, 1]
        var confidence = Math.Clamp(parsed.Confidence, 0d, 1d);

        if (body?.Usage is not null)
        {
            _logger.LogInformation(
                "AI classification completed (promptTokens={PromptTokens}, completionTokens={CompletionTokens})",
                body.Usage.PromptTokens,
                body.Usage.CompletionTokens);
        }

        return Result<Classification>.Ok(new Classification(cat, confidence));
    }

    private static string ExtractJsonBlock(string raw)
    {
        var start = raw.IndexOf('{');
        var end = raw.LastIndexOf('}');
        if (start >= 0 && end > start)
            return raw[start..(end + 1)];

        return raw.Trim();
    }

    private static bool TryDeserialize<T>(string json, out T? result)
    {
        try
        {
            result = JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return result is not null;
        }
        catch (JsonException)
        {
            result = default;
            return false;
        }
    }

    private sealed record AiClassification(string Category, double Confidence);
    private sealed record ChatResponse(List<ChatChoice>? Choices, ChatUsage? Usage);
    private sealed record ChatChoice(ChatMessage? Message);
    private sealed record ChatMessage(string? Content);
    private sealed record ChatUsage(int PromptTokens, int CompletionTokens);
}
