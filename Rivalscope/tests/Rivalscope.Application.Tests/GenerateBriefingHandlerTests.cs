using Moq;
using Rivalscope.Application.Features.Briefings;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Tests;

public class GenerateBriefingHandlerTests
{
    private readonly Mock<IBriefingRepository> _briefingRepo = new();
    private readonly Mock<IChangeEventRepository> _changeRepo = new();

    [Fact]
    public async Task Handle_WithChanges_GeneratesBriefing()
    {
        var competitorId = Guid.NewGuid();
        var teamId = Guid.NewGuid();

        _changeRepo.Setup(r => r.ListByCompetitorAsync(competitorId,
                It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 0.3,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ChangeEvent>
            {
                new(Guid.NewGuid(), competitorId, teamId, "old", "new",
                    "Enterprise plan increased to $149", 0.85)
            });

        var handler = new GenerateBriefingHandler(_briefingRepo.Object, _changeRepo.Object);
        var result = await handler.Handle(
            new GenerateBriefingCommand(teamId, competitorId,
                DateTime.UtcNow.AddDays(-7), DateTime.UtcNow),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Complete", result.Value!.Status);
        Assert.Contains("Enterprise plan", result.Value.Status);
    }

    [Fact]
    public async Task Handle_NoChanges_GeneratesEmptyBriefing()
    {
        _changeRepo.Setup(r => r.ListByCompetitorAsync(It.IsAny<Guid>(),
                It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 0.3,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ChangeEvent>());

        var handler = new GenerateBriefingHandler(_briefingRepo.Object, _changeRepo.Object);
        var result = await handler.Handle(
            new GenerateBriefingCommand(Guid.NewGuid(), Guid.NewGuid(),
                DateTime.UtcNow.AddDays(-7), DateTime.UtcNow),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Complete", result.Value!.Status);
    }
}
