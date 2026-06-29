using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Rivalscope.Infrastructure.Adapters;

public class SlackAlertAdapter
{
    private readonly HttpClient _http;
    private readonly ILogger<SlackAlertAdapter> _logger;

    public SlackAlertAdapter(HttpClient http, ILogger<SlackAlertAdapter> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<bool> SendAlertAsync(string webhookUrl, string message)
    {
        var redactedUrl = RedactWebhookUrl(webhookUrl);
        _logger.LogInformation("Sending Slack alert to {WebhookUrl}", redactedUrl);
        _logger.LogTrace("Slack payload: {Payload}", message);

        var payload = JsonSerializer.Serialize(new { text = message });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _http.PostAsync(webhookUrl, content);

        _logger.LogInformation("Slack alert to {WebhookUrl} responded with {Status}",
            redactedUrl, (int)response.StatusCode);
        return response.IsSuccessStatusCode;
    }

    private static string RedactWebhookUrl(string url)
    {
        if (string.IsNullOrEmpty(url)) return url;
        var idx = url.LastIndexOf('/');
        return idx > 0 ? url[..idx] + "/***" : url;
    }
}
