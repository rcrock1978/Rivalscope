using Bunit;

namespace Rivalscope.BlazorUi.Tests;

public class ChangesPageTests : TestContext
{
    [Fact]
    public void ChangesPage_RendersHeading()
    {
        var cut = RenderComponent<Pages.Changes>(parameters =>
            parameters.Add(p => p.CompetitorId, Guid.NewGuid().ToString()));

        var heading = cut.Find("h3");
        Assert.Equal("Recent Changes", heading.TextContent);
    }

    [Fact]
    public void ChangesPage_ShowsLoadingState()
    {
        var cut = RenderComponent<Pages.Changes>(parameters =>
            parameters.Add(p => p.CompetitorId, Guid.NewGuid().ToString()));

        cut.MarkupMatches("<h3>Recent Changes</h3><p>Loading...</p>");
    }
}
