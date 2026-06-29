using Bunit;

namespace Rivalscope.BlazorUi.Tests;

public class NavMenuTests : TestContext
{
    [Fact]
    public void NavMenu_RendersHeading()
    {
        var cut = RenderComponent<Shared.NavMenu>();
        Assert.Contains("Rivalscope", cut.Markup);
    }

    [Fact]
    public void NavMenu_HasCompetitorsLink()
    {
        var cut = RenderComponent<Shared.NavMenu>();
        var link = cut.Find("a[href='/competitors']");
        Assert.NotNull(link);
    }
}
