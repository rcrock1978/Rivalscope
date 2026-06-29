using Rivalscope.Application.Features.ChangeDetection;

namespace Rivalscope.Application.Tests;

public class FeedbackRetrainingServiceTests
{
    private readonly FeedbackRetrainingService _service = new(new SourceMonitorService());

    [Fact]
    public void AdjustScore_LowFeedback_NoChange()
    {
        var result = _service.AdjustScore(0.5, "Relevant", 5);
        Assert.Equal(0.5, result);
    }

    [Fact]
    public void AdjustScore_RelevantFeedback_IncreasesScore()
    {
        var result = _service.AdjustScore(0.5, "Relevant", 15);
        Assert.Equal(0.55, result);
    }

    [Fact]
    public void AdjustScore_IrrelevantFeedback_DecreasesScore()
    {
        var result = _service.AdjustScore(0.5, "Irrelevant", 15);
        Assert.Equal(0.4, result);
    }

    [Fact]
    public void AdjustScore_ClampsToZero()
    {
        var result = _service.AdjustScore(0.05, "Irrelevant", 15);
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void AdjustScore_ClampsToOne()
    {
        var result = _service.AdjustScore(0.97, "Relevant", 15);
        Assert.Equal(1.0, result);
    }
}
