using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.Briefings;

public record GenerateBriefingCommand(
    Guid TeamId, Guid CompetitorId,
    DateTime TimeRangeStart, DateTime TimeRangeEnd
) : IRequest<Result<BriefingResponse>>;

public record BriefingResponse(Guid BriefingId, string Status);

public class GenerateBriefingHandler
    : IRequestHandler<GenerateBriefingCommand, Result<BriefingResponse>>
{
    private readonly IBriefingRepository _repo;
    private readonly IChangeEventRepository _changeRepo;
    private readonly IPublisher _publisher;
    private readonly ILogger<GenerateBriefingHandler> _logger;

    public GenerateBriefingHandler(IBriefingRepository repo, IChangeEventRepository changeRepo,
        IPublisher publisher, ILogger<GenerateBriefingHandler> logger)
    {
        _repo = repo;
        _changeRepo = changeRepo;
        _publisher = publisher;
        _logger = logger;
    }

    public async Task<Result<BriefingResponse>> Handle(GenerateBriefingCommand request,
        CancellationToken ct)
    {
        _logger.LogDebug("Generating briefing for competitor {CompetitorId}, team {TeamId}, range {Start} to {End}",
            request.CompetitorId, request.TeamId, request.TimeRangeStart, request.TimeRangeEnd);

        var changes = await _changeRepo.ListByCompetitorAsync(
            request.CompetitorId, request.TimeRangeStart, request.TimeRangeEnd,
            minScore: 0.3, ct);

        _logger.LogTrace("Found {ChangeCount} changes for competitor {CompetitorId}", changes.Count, request.CompetitorId);

        var changeCount = changes.Count;
        var summary = changeCount > 0
            ? $"{changeCount} meaningful change(s) detected. {changes.First().DiffSummary}"
            : "No significant changes in this period.";

        var briefing = new Briefing(
            request.TeamId, request.CompetitorId,
            "Competitor Briefing", request.TimeRangeStart, request.TimeRangeEnd);
        briefing.Complete(summary);

        await _repo.AddAsync(briefing, ct);
        _logger.LogTrace("Briefing {BriefingId} persisted", briefing.Id);

        await _publisher.Publish(new BriefingGeneratedNotification(
            briefing.Id, request.CompetitorId, request.TeamId,
            "Competitor Briefing", changeCount, briefing.CreatedOn), ct);
        _logger.LogTrace("BriefingGeneratedNotification published for briefing {BriefingId}", briefing.Id);

        _logger.LogInformation("Briefing {BriefingId} generated for competitor {CompetitorId} with {ChangeCount} changes",
            briefing.Id, request.CompetitorId, changeCount);
        return Result<BriefingResponse>.Success(
            new BriefingResponse(briefing.Id, briefing.Status.ToString()));
    }
}
