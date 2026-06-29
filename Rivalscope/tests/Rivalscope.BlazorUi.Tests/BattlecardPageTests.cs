using Bunit;

namespace Rivalscope.BlazorUi.Tests;

public class BattlecardPageTests : TestContext
{
    [Fact]
    public void BattlecardPage_RendersHeading()
    {
        var cut = RenderComponent<Pages.Battlecards>(parameters =>
            parameters.Add(p => p.CompetitorId, Guid.NewGuid().ToString()));

        Assert.Contains("Battlecard", cut.Markup);
    }

    [Fact]
    public void BattlecardPage_ShowsGenerateButton_WhenNull()
    {
        var cut = RenderComponent<Pages.Battlecards>(parameters =>
            parameters.Add(p => p.CompetitorId, Guid.NewGuid().ToString()));

        var button = cut.Find("button");
        Assert.NotNull(button);
        Assert.Contains("Generate", button.TextContent);
    }
}
