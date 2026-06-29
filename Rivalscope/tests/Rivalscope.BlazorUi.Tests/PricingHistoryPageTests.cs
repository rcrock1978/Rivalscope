using Bunit;

namespace Rivalscope.BlazorUi.Tests;

public class PricingHistoryPageTests : TestContext
{
    [Fact]
    public void PricingHistory_RendersHeading()
    {
        var cut = RenderComponent<Pages.PricingHistory>(parameters =>
            parameters.Add(p => p.CompetitorId, Guid.NewGuid().ToString()));

        Assert.Contains("Pricing History", cut.Markup);
    }

    [Fact]
    public void PricingHistory_NullData_ShowsLoading()
    {
        var cut = RenderComponent<Pages.PricingHistory>(parameters =>
            parameters.Add(p => p.CompetitorId, Guid.NewGuid().ToString()));

        cut.MarkupMatches("<h3>Pricing History</h3><p>Loading...</p>");
    }
}
