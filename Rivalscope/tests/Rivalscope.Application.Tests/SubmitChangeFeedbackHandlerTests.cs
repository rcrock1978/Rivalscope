using Moq;
using Rivalscope.Application.Features.ChangeDetection;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Tests;

public class SubmitChangeFeedbackHandlerTests
{
    private readonly Mock<IChangeEventRepository> _repo = new();

    [Fact]
    public async Task Handle_ValidFeedback_UpdatesAndSaves()
    {
        var changeEvent = new ChangeEvent(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "old", "new", "change", 0.5);
        _repo.Setup(r => r.GetByIdAsync(changeEvent.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(changeEvent);

        var handler = new SubmitChangeFeedbackHandler(_repo.Object);
        var result = await handler.Handle(
            new SubmitChangeFeedbackCommand(changeEvent.Id, "Relevant"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(FeedbackState.Relevant, changeEvent.UserFeedback);
        _repo.Verify(r => r.UpdateAsync(changeEvent, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidFeedback_ReturnsFailure()
    {
        var handler = new SubmitChangeFeedbackHandler(_repo.Object);
        var result = await handler.Handle(
            new SubmitChangeFeedbackCommand(Guid.NewGuid(), "InvalidFeedback"),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Contains("Invalid feedback", result.Error);
    }

    [Fact]
    public async Task Handle_NonExistentChangeEvent_ReturnsFailure()
    {
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ChangeEvent?)null);

        var handler = new SubmitChangeFeedbackHandler(_repo.Object);
        var result = await handler.Handle(
            new SubmitChangeFeedbackCommand(Guid.NewGuid(), "Irrelevant"),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Contains("not found", result.Error);
    }
}
