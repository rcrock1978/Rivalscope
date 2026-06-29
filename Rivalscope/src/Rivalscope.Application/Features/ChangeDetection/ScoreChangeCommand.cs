using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.ChangeDetection;

public record ScoreChangeCommand(
    Guid SourceId, Guid CompetitorId, Guid TeamId,
    string? PreviousContent, string? CurrentContent,
    string? DiffSummary
) : IRequest<Result<ChangeScoredResponse>>;

public record ChangeScoredResponse(
    Guid ChangeEventId, double SignificanceScore, DateTime DetectedAt);

public class ScoreChangeHandler : IRequestHandler<ScoreChangeCommand, Result<ChangeScoredResponse>>
{
    private readonly SourceMonitorService _monitor;
    private readonly IChangeEventRepository _repo;
    private readonly IPublisher _publisher;
    private readonly ILogger<ScoreChangeHandler> _logger;

    public ScoreChangeHandler(SourceMonitorService monitor, IChangeEventRepository repo,
        IPublisher publisher, ILogger<ScoreChangeHandler> logger)
    {
        _monitor = monitor;
        _repo = repo;
        _publisher = publisher;
        _logger = logger;
    }

    public async Task<Result<ChangeScoredResponse>> Handle(ScoreChangeCommand request,
        CancellationToken ct)
    {
        _logger.LogDebug("Scoring change for source {SourceId}, competitor {CompetitorId}", request.SourceId, request.CompetitorId);

        var score = _monitor.ScoreSignificance(request.PreviousContent, request.CurrentContent);

        _logger.LogTrace("Significance score computed: {Score}", score);

        var changeEvent = new ChangeEvent(
            request.SourceId, request.CompetitorId, request.TeamId,
            request.PreviousContent, request.CurrentContent, request.DiffSummary, score);

        await _repo.AddAsync(changeEvent, ct);
        _logger.LogTrace("Change event {EventId} persisted", changeEvent.Id);

        await _publisher.Publish(new ChangeScoredNotification(
            changeEvent.Id, request.SourceId, request.CompetitorId, request.TeamId,
            request.DiffSummary, score, changeEvent.DetectedAt), ct);
        _logger.LogTrace("ChangeScoredNotification published for event {EventId}", changeEvent.Id);

        _logger.LogInformation("Change scored: Event={EventId}, Score={Score}, Source={SourceId}",
            changeEvent.Id, score, request.SourceId);
        return Result<ChangeScoredResponse>.Success(new ChangeScoredResponse(
            changeEvent.Id, score, changeEvent.DetectedAt));
    }
}
