using Rivalscope.Application.Features.ChangeDetection;

namespace Rivalscope.Application.Tests;

public class SourceMonitorServiceTests
{
    private readonly SourceMonitorService _service = new();

    [Fact]
    public void HashContent_ReturnsConsistentHash()
    {
        var hash1 = _service.HashContent("hello world");
        var hash2 = _service.HashContent("hello world");
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void HashContent_DifferentInput_DifferentHash()
    {
        var hash1 = _service.HashContent("hello");
        var hash2 = _service.HashContent("world");
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void ComputeDiff_IdenticalContent_ReturnsNull()
    {
        Assert.Null(_service.ComputeDiff("same", "same"));
    }

    [Fact]
    public void ComputeDiff_AddedLine_DetectsAddition()
    {
        var result = _service.ComputeDiff("line1", "line1\nline2");
        Assert.Contains("Added", result);
    }

    [Fact]
    public void ComputeDiff_RemovedLine_DetectsRemoval()
    {
        var result = _service.ComputeDiff("line1\nline2", "line1");
        Assert.Contains("Removed", result);
    }

    [Fact]
    public void ComputeDiff_ModifiedLine_DetectsModification()
    {
        var result = _service.ComputeDiff("old text", "new text");
        Assert.Contains("Modified", result);
    }

    [Fact]
    public void ComputeDiff_NullInput_ReturnsNull()
    {
        Assert.Null(_service.ComputeDiff(null, "content"));
        Assert.Null(_service.ComputeDiff("content", null));
    }

    [Fact]
    public void ScoreSignificance_IdenticalContent_ReturnsZero()
    {
        Assert.Equal(0.0, _service.ScoreSignificance("same", "same"));
    }

    [Fact]
    public void ScoreSignificance_MajorityChanged_ReturnsHighScore()
    {
        var score = _service.ScoreSignificance(
            "line1\nline2\nline3\nline4\nline5",
            "new1\nnew2\nnew3\nnew4\nnew5");
        Assert.True(score > 0.5);
    }

    [Fact]
    public void ScoreSignificance_CapsAtOne()
    {
        var score = _service.ScoreSignificance("", new string('x', 2000));
        Assert.True(score <= 1.0);
    }
}
