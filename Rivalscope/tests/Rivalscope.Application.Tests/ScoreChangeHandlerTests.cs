using Moq;
using Rivalscope.Application.Features.ChangeDetection;
using Rivalscope.Application.Ports;

namespace Rivalscope.Application.Tests;

public class ScoreChangeHandlerTests
{
    private readonly Mock<IChangeEventRepository> _repo = new();
    private readonly SourceMonitorService _monitor = new();

    [Fact]
    public async Task Handle_SignificantChange_ReturnsScore()
    {
        var handler = new ScoreChangeHandler(_monitor, _repo.Object);
        var command = new ScoreChangeCommand(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "old content here", "new content with significant changes", "Content changed");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value!.SignificanceScore > 0);
        Assert.NotEqual(Guid.Empty, result.Value.ChangeEventId);
    }

    [Fact]
    public async Task Handle_NoChange_ReturnsZeroScore()
    {
        var handler = new ScoreChangeHandler(_monitor, _repo.Object);
        var command = new ScoreChangeCommand(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "same content", "same content", null);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(0.0, result.Value!.SignificanceScore);
    }
}
