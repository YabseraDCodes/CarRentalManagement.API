using System.Net;
using System.Text.RegularExpressions;

namespace CarRentalManagement.API.Notifications;

public class TemplateRenderer
{
    private static readonly Regex HtmlTagRegex = new("<.*?>", RegexOptions.Compiled);
    private readonly string _templatesRoot;

    public TemplateRenderer(IWebHostEnvironment env)
    {
        _templatesRoot = Path.Combine(env.ContentRootPath, "Templates");
    }

    public async Task<(string HtmlBody, string TextBody)> RenderAsync(
        string templateName,
        string culture,
        IDictionary<string, string> values,
        CancellationToken ct = default)
    {
        var htmlPath = Path.Combine(_templatesRoot, $"{templateName}.{culture}.html");
        var textPath = Path.Combine(_templatesRoot, $"{templateName}.{culture}.txt");

        var html = await File.ReadAllTextAsync(htmlPath, ct);
        var text = await File.ReadAllTextAsync(textPath, ct);

        foreach (var (key, rawValue) in values)
        {
            var token = $"{{{{{key}}}}}";
            var cleanValue = StripControlChars(rawValue);

            // Encode at substitution time for HTML; strip tags for plain text
            html = html.Replace(token, WebUtility.HtmlEncode(cleanValue));
            text = text.Replace(token, HtmlTagRegex.Replace(cleanValue, string.Empty));
        }

        return (html, text);
    }

    private static string StripControlChars(string input)
        => string.Concat(input.Where(c => !char.IsControl(c) || c == ' '));
}
