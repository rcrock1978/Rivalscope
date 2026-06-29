using Moq;
using Rivalscope.Application.Features.SourceRegistry;
using Rivalscope.Application.Ports;

namespace Rivalscope.Application.Tests;

public class RegisterCompetitorHandlerTests
{
    [Fact]
    public async Task Handle_ValidRequest_ReturnsSuccess()
    {
        var repo = new Mock<ICompetitorRepository>();
        var handler = new RegisterCompetitorHandler(repo.Object);

        var command = new RegisterCompetitorCommand(
            Guid.NewGuid(), "Acme Corp", "Test",
            new List<SourceInput>
            {
                new("https://acme.com/pricing", "webPage", 6)
            });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Acme Corp", result.Value!.Name);
        Assert.Equal("Draft", result.Value.LifecycleState);
    }

    [Fact]
    public async Task Handle_InvalidSourceType_ReturnsFailure()
    {
        var repo = new Mock<ICompetitorRepository>();
        var handler = new RegisterCompetitorHandler(repo.Object);

        var command = new RegisterCompetitorCommand(
            Guid.NewGuid(), "Acme Corp", null,
            new List<SourceInput>
            {
                new("https://acme.com", "invalidType", null)
            });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Contains("Invalid source type", result.Error);
    }
}
