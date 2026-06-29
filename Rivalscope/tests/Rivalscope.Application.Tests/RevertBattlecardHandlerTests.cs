using Moq;
using Rivalscope.Application.Features.Battlecards;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Tests;

public class RevertBattlecardHandlerTests
{
    [Fact]
    public async Task Handle_RevertsToPreviousVersion()
    {
        var repo = new Mock<IBattlecardRepository>();
        var previousVersionId = Guid.NewGuid();

        var handler = new RevertBattlecardHandler(repo.Object);
        var result = await handler.Handle(
            new RevertBattlecardCommand(Guid.NewGuid(), Guid.NewGuid(), previousVersionId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }
}
