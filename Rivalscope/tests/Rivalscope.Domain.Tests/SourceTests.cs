using Rivalscope.Domain.Entities;

namespace Rivalscope.Domain.Tests;

public class SourceTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var source = new Source(
            Guid.NewGuid(), Guid.NewGuid(), "https://example.com/rss", SourceType.RssFeed);

        Assert.Equal(SourceType.RssFeed, source.Type);
        Assert.Equal(LifecycleState.Draft, source.LifecycleState);
        Assert.Equal(HealthStatus.Unknown, source.Health);
        Assert.Null(source.LastCheckedAt);
    }

    [Fact]
    public void Constructor_CustomFetchInterval()
    {
        var source = new Source(Guid.NewGuid(), Guid.NewGuid(), "https://x.com",
            SourceType.SocialProfile, TimeSpan.FromHours(1));

        Assert.Equal(TimeSpan.FromHours(1), source.FetchInterval);
    }

    [Fact]
    public void Constructor_DefaultFetchInterval()
    {
        var source = new Source(Guid.NewGuid(), Guid.NewGuid(), "https://x.com",
            SourceType.SocialProfile);

        Assert.Equal(TimeSpan.FromHours(6), source.FetchInterval);
    }

    [Fact]
    public void TransitionTo_ChangesLifecycleState()
    {
        var source = new Source(Guid.NewGuid(), Guid.NewGuid(), "https://x.com", SourceType.WebPage);
        source.TransitionTo(LifecycleState.Active);
        Assert.Equal(LifecycleState.Active, source.LifecycleState);
    }

    [Fact]
    public void SetHealth_UpdatesHealth()
    {
        var source = new Source(Guid.NewGuid(), Guid.NewGuid(), "https://x.com", SourceType.WebPage);
        source.SetHealth(HealthStatus.Degraded);
        Assert.Equal(HealthStatus.Degraded, source.Health);
    }
}
