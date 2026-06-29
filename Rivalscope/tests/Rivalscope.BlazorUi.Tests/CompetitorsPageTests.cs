using AngleSharp.Dom;
using Bunit;

namespace Rivalscope.BlazorUi.Tests;

public class CompetitorsPageTests : TestContext
{
    [Fact]
    public void CompetitorsPage_RendersLoadingState()
    {
        var cut = RenderComponent<Pages.Competitors>();
        cut.MarkupMatches("<h3>Competitors</h3><p>Loading...</p>");
    }

    [Fact]
    public void CompetitorsPage_HasCorrectHeading()
    {
        var cut = RenderComponent<Pages.Competitors>();
        var heading = cut.Find("h3");
        Assert.Equal("Competitors", heading.TextContent);
    }
}
