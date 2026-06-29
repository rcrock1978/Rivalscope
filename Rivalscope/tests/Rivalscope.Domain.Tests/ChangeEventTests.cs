using Rivalscope.Domain.Entities;

namespace Rivalscope.Domain.Tests;

public class ChangeEventTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var now = DateTime.UtcNow;
        var e = new ChangeEvent(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "old content", "new content", "Price changed from $99 to $149", 0.85);

        Assert.NotEqual(Guid.Empty, e.Id);
        Assert.Equal("Price changed from $99 to $149", e.DiffSummary);
        Assert.Equal(0.85, e.SignificanceScore);
        Assert.Equal(FeedbackState.Unset, e.UserFeedback);
        Assert.True(e.DetectedAt >= now - TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetFeedback_UpdatesFeedbackState()
    {
        var e = new ChangeEvent(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            null, null, "change", 0.5);

        e.SetFeedback(FeedbackState.Relevant);
        Assert.Equal(FeedbackState.Relevant, e.UserFeedback);

        e.SetFeedback(FeedbackState.Irrelevant);
        Assert.Equal(FeedbackState.Irrelevant, e.UserFeedback);
    }

    [Fact]
    public void SignificanceScore_RangesFromZeroToOne()
    {
        var e = new ChangeEvent(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "a", "b", "change", 0.0);
        Assert.Equal(0.0, e.SignificanceScore);

        e = new ChangeEvent(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "a", "b", "change", 1.0);
        Assert.Equal(1.0, e.SignificanceScore);
    }
}
