using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Rivalscope.Infrastructure.Adapters;

public class AiServiceClient
{
    private readonly HttpClient _http;
    private readonly ILogger<AiServiceClient> _logger;

    public AiServiceClient(HttpClient http, ILogger<AiServiceClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<string> GenerateSummaryAsync(string changes)
    {
        var sw = Stopwatch.StartNew();
        var inputPreview = changes.Length > 200 ? changes[..200] + "..." : changes;
        _logger.LogInformation("Calling AI summarization service (input length: {Length} chars)", changes.Length);
        _logger.LogTrace("AI summarization input preview: {InputPreview}", inputPreview);

        var response = await _http.PostAsJsonAsync("http://localhost:8000/api/summarize",
            new { changes });
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SummaryResponse>();

        sw.Stop();
        _logger.LogInformation("AI summarization completed in {ElapsedMs}ms, summary length: {SummaryLength} chars",
            sw.ElapsedMilliseconds, result?.Summary?.Length ?? 0);
        return result?.Summary ?? "Summary unavailable";
    }

    private record SummaryResponse(string Summary);
}
