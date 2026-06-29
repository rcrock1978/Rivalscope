using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;

namespace Rivalscope.Application.Features.ChangeDetection;

public class SourceMonitorService
{
    private readonly ILogger<SourceMonitorService> _logger;

    public SourceMonitorService(ILogger<SourceMonitorService> logger)
    {
        _logger = logger;
    }

    public string HashContent(string content)
    {
        _logger.LogTrace("Hashing content of length {Length}", content.Length);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        var hash = Convert.ToHexString(bytes).ToLowerInvariant();
        _logger.LogTrace("Content hashed: {Hash}", hash);
        return hash;
    }

    public string? ComputeDiff(string? previous, string? current)
    {
        _logger.LogTrace("Computing diff: previous length={PrevLen}, current length={CurrLen}",
            previous?.Length ?? 0, current?.Length ?? 0);

        if (previous is null || current is null)
        {
            _logger.LogTrace("Diff skipped: one or both inputs are null");
            return null;
        }
        if (previous == current)
        {
            _logger.LogTrace("Diff skipped: content unchanged");
            return null;
        }

        var prevLines = previous.Split('\n');
        var currLines = current.Split('\n');
        var diff = new StringBuilder();

        var maxLen = Math.Max(prevLines.Length, currLines.Length);
        for (var i = 0; i < maxLen; i++)
        {
            var prevLine = i < prevLines.Length ? prevLines[i].Trim() : "";
            var currLine = i < currLines.Length ? currLines[i].Trim() : "";

            if (prevLine != currLine)
            {
                if (!string.IsNullOrEmpty(prevLine) && !string.IsNullOrEmpty(currLine))
                    diff.AppendLine($"- Modified: \"{Truncate(prevLine, 60)}\" → \"{Truncate(currLine, 60)}\"");
                else if (!string.IsNullOrEmpty(prevLine))
                    diff.AppendLine($"- Removed: \"{Truncate(prevLine, 60)}\"");
                else if (!string.IsNullOrEmpty(currLine))
                    diff.AppendLine($"+ Added: \"{Truncate(currLine, 60)}\"");
            }
        }

        var result = diff.Length > 0 ? diff.ToString().TrimEnd() : "Content changed";
        _logger.LogTrace("Diff computed: {LineCount} lines changed", result.Count(c => c == '\n') + 1);
        return result;
    }

    public double ScoreSignificance(string? previous, string? current)
    {
        _logger.LogTrace("Scoring significance: previous length={PrevLen}, current length={CurrLen}",
            previous?.Length ?? 0, current?.Length ?? 0);

        if (previous is null || current is null)
        {
            _logger.LogTrace("Significance score: 0 (null input)");
            return 0.0;
        }
        if (previous == current)
        {
            _logger.LogTrace("Significance score: 0 (identical content)");
            return 0.0;
        }

        var diffOutput = ComputeDiff(previous, current);
        if (diffOutput is null || diffOutput == "Content changed")
        {
            _logger.LogTrace("Significance score: 0 (no meaningful diff)");
            return 0.0;
        }

        var changeCount = diffOutput.Count(c => c == '\n') + 1;
        var totalLines = Math.Max(
            previous.Split('\n').Length,
            current.Split('\n').Length);

        var ratio = totalLines > 0 ? (double)changeCount / totalLines : 0;
        var score = Math.Min(1.0, ratio * 2);

        _logger.LogDebug("Significance score: {Score} (changed {ChangeCount}/{TotalLines} lines)", score, changeCount, totalLines);
        return score;
    }

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength] + "...";
}
