using Rivalscope.Domain.Entities;

namespace Rivalscope.Domain.Tests;

public class CompetitorTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var teamId = Guid.NewGuid();
        var c = new Competitor(teamId, "Acme Corp", "ERP competitor");

        Assert.NotEqual(Guid.Empty, c.Id);
        Assert.Equal(teamId, c.TeamId);
        Assert.Equal("Acme Corp", c.Name);
        Assert.Equal("ERP competitor", c.Description);
        Assert.Equal(LifecycleState.Draft, c.LifecycleState);
        Assert.Empty(c.Sources);
    }

    [Fact]
    public void Constructor_AllowsNullDescription()
    {
        var c = new Competitor(Guid.NewGuid(), "Acme Corp", null);
        Assert.Null(c.Description);
    }

    [Fact]
    public void AddSource_AddsToCollection()
    {
        var c = new Competitor(Guid.NewGuid(), "Acme", null);
        var s = new Source(Guid.NewGuid(), Guid.NewGuid(), "https://example.com", SourceType.WebPage);

        c.AddSource(s);

        Assert.Single(c.Sources);
        Assert.Contains(s, c.Sources);
    }

    [Theory]
    [InlineData(LifecycleState.Draft, LifecycleState.Active)]
    [InlineData(LifecycleState.Active, LifecycleState.Paused)]
    [InlineData(LifecycleState.Paused, LifecycleState.Archived)]
    public void TransitionTo_ChangesState(LifecycleState from, LifecycleState to)
    {
        var c = new Competitor(Guid.NewGuid(), "Acme", null);
        c.TransitionTo(from);
        c.TransitionTo(to);
        Assert.Equal(to, c.LifecycleState);
    }
}
