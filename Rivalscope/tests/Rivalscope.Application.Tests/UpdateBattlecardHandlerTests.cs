using Moq;
using Rivalscope.Application.Features.Battlecards;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Tests;

public class UpdateBattlecardHandlerTests
{
    private readonly Mock<IBattlecardRepository> _repo = new();

    [Fact]
    public async Task Handle_NewBattlecard_Creates()
    {
        _repo.Setup(r => r.GetByCompetitorAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Battlecard?)null);

        var handler = new UpdateBattlecardHandler(_repo.Object);
        var result = await handler.Handle(
            new UpdateBattlecardCommand(Guid.NewGuid(), Guid.NewGuid(),
                "{\"pricing\": {\"plan\": \"Enterprise\"}}"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value!.Version); // Incremented from 1 in Update()
        _repo.Verify(r => r.AddAsync(It.IsAny<Battlecard>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ExistingBattlecard_Updates()
    {
        var competitorId = Guid.NewGuid();
        var existing = new Battlecard(Guid.NewGuid(), competitorId);
        _repo.Setup(r => r.GetByCompetitorAsync(competitorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var handler = new UpdateBattlecardHandler(_repo.Object);
        var result = await handler.Handle(
            new UpdateBattlecardCommand(competitorId, Guid.NewGuid(),
                "{\"features\": {\"new\": \"AI scoring\"}}"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        _repo.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }
}
