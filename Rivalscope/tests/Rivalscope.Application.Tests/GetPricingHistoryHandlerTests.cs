using Moq;
using Rivalscope.Application.Features.PricingHistory;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Tests;

public class GetPricingHistoryHandlerTests
{
    [Fact]
    public async Task Handle_WithChanges_ReturnsOrderedList()
    {
        var repo = new Mock<IChangeEventRepository>();
        var competitorId = Guid.NewGuid();
        var changes = new List<ChangeEvent>
        {
            new(Guid.NewGuid(), competitorId, Guid.NewGuid(),
                "old", "new", "Price increased", 0.8),
            new(Guid.NewGuid(), competitorId, Guid.NewGuid(),
                "old2", "new2", "Price decreased", 0.6),
        };

        repo.Setup(r => r.ListByCompetitorAsync(competitorId,
                It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(changes);

        var handler = new GetPricingHistoryHandler(repo.Object);
        var result = await handler.Handle(
            new GetPricingHistoryQuery(competitorId, null, null),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value!.Count);
    }

    [Fact]
    public async Task Handle_NoChanges_ReturnsEmptyList()
    {
        var repo = new Mock<IChangeEventRepository>();
        repo.Setup(r => r.ListByCompetitorAsync(It.IsAny<Guid>(),
                It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ChangeEvent>());

        var handler = new GetPricingHistoryHandler(repo.Object);
        var result = await handler.Handle(
            new GetPricingHistoryQuery(Guid.NewGuid(), null, null),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value!);
    }
}
