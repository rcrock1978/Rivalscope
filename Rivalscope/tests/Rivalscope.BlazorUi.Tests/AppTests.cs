using Bunit;

namespace Rivalscope.BlazorUi.Tests;

public class AppTests : TestContext
{
    [Fact]
    public void App_RendersWithoutError()
    {
        var cut = RenderComponent<App>();
        Assert.NotNull(cut);
    }

    [Fact]
    public void App_HasRouter()
    {
        var cut = RenderComponent<App>();
        var html = cut.Markup;
        Assert.Contains("Rivalscope.BlazorUi", html);
    }
}
