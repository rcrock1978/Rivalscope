using Bunit;

namespace Rivalscope.BlazorUi.Tests;

public class BriefingsPageTests : TestContext
{
    [Fact]
    public void BriefingsPage_RendersHeading()
    {
        var cut = RenderComponent<Pages.Briefings>(parameters =>
            parameters.Add(p => p.CompetitorId, Guid.NewGuid().ToString()));

        Assert.Contains("Briefings", cut.Markup);
    }

    [Fact]
    public void BriefingsPage_HasGenerateButton_WhenEmpty()
    {
        var cut = RenderComponent<Pages.Briefings>(parameters =>
            parameters.Add(p => p.CompetitorId, Guid.NewGuid().ToString()));

        var button = cut.Find("button");
        Assert.NotNull(button);
        Assert.Contains("Generate", button.TextContent);
    }
}
