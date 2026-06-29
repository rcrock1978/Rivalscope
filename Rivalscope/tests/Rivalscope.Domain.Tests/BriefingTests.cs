using Rivalscope.Domain.Entities;

namespace Rivalscope.Domain.Tests;

public class BriefingTests
{
    [Fact]
    public void Constructor_StartsGenerating()
    {
        var b = new Briefing(Guid.NewGuid(), Guid.NewGuid(), "Test Briefing",
            DateTime.UtcNow.AddDays(-7), DateTime.UtcNow);

        Assert.Equal(BriefingStatus.Generating, b.Status);
        Assert.Null(b.GeneratedAt);
    }

    [Fact]
    public void Complete_SetsStatusAndTimestamp()
    {
        var b = new Briefing(Guid.NewGuid(), Guid.NewGuid(), "Test",
            DateTime.UtcNow.AddDays(-7), DateTime.UtcNow);

        b.Complete("3 meaningful changes detected");

        Assert.Equal(BriefingStatus.Complete, b.Status);
        Assert.Equal("3 meaningful changes detected", b.Summary);
        Assert.NotNull(b.GeneratedAt);
    }

    [Fact]
    public void MarkFailed_SetsStatus()
    {
        var b = new Briefing(Guid.NewGuid(), Guid.NewGuid(), "Test",
            DateTime.UtcNow.AddDays(-7), DateTime.UtcNow);

        b.MarkFailed();

        Assert.Equal(BriefingStatus.Failed, b.Status);
        Assert.NotNull(b.GeneratedAt);
    }
}
