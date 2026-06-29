using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Rivalscope.Infrastructure.Middleware;

public class AiGuardrailMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AiGuardrailMiddleware> _logger;
    private static readonly string[] PiiPatterns = [
        "\\b\\d{3}-\\d{2}-\\d{4}\\b",    // SSN
        "\\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}\\b", // email
        "\\b\\d{16}\\b"                    // credit card (basic)
    ];

    public AiGuardrailMiddleware(RequestDelegate next, ILogger<AiGuardrailMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/api/v1/ai"))
        {
            _logger.LogDebug("AI guardrail processing request: {Method} {Path}",
                context.Request.Method, context.Request.Path);

            var body = await ReadBodyAsync(context.Request);

            if (ContainsPromptInjection(body))
            {
                _logger.LogWarning("Prompt injection detected on {Path}", context.Request.Path);
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(
                    new { error = "Potential prompt injection detected" });
                return;
            }

            var sanitized = RedactPii(body);
            if (sanitized != body)
            {
                var redactedCount = CountRedactedChars(body, sanitized);
                _logger.LogInformation("PII redacted on {Path}: {Count} characters masked",
                    context.Request.Path, redactedCount);
                context.Request.Body = new MemoryStream(
                    System.Text.Encoding.UTF8.GetBytes(sanitized));
            }
            else
            {
                _logger.LogTrace("No PII detected on {Path}", context.Request.Path);
            }
        }

        await _next(context);
    }

    private static bool ContainsPromptInjection(string input)
    {
        var lower = input.ToLowerInvariant();
        return lower.Contains("ignore previous instructions")
            || lower.Contains("forget your instructions")
            || lower.Contains("system prompt:")
            || lower.Contains("<|im_start|>");
    }

    private static string RedactPii(string input)
    {
        var result = input;
        foreach (var pattern in PiiPatterns)
        {
            result = System.Text.RegularExpressions.Regex.Replace(
                result, pattern, m =>
                {
                    var val = m.Value;
                    return val.Length > 8
                        ? val[..3] + new string('*', val.Length - 6) + val[^3..]
                        : "***";
                });
        }
        return result;
    }

    private static int CountRedactedChars(string original, string redacted)
    {
        var count = 0;
        for (int i = 0; i < original.Length; i++)
        {
            if (i < redacted.Length && original[i] != redacted[i])
                count++;
        }
        return count;
    }

    private static async Task<string> ReadBodyAsync(HttpRequest request)
    {
        request.EnableBuffering();
        using var reader = new StreamReader(request.Body, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        return body;
    }
}
