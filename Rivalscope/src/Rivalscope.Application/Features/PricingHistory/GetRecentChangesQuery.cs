using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.PricingHistory;

public record GetRecentChangesQuery(
    Guid CompetitorId, DateTime? From, DateTime? To, double? MinScore
) : IRequest<Result<List<ChangeEventDto>>>;

public record ChangeEventDto(
    Guid Id, Guid SourceId, DateTime DetectedAt,
    string? DiffSummary, double SignificanceScore, string? Feedback);

public class GetRecentChangesHandler
    : IRequestHandler<GetRecentChangesQuery, Result<List<ChangeEventDto>>>
{
    private readonly IChangeEventRepository _repo;
    private readonly ILogger<GetRecentChangesHandler> _logger;

    public GetRecentChangesHandler(IChangeEventRepository repo, ILogger<GetRecentChangesHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<List<ChangeEventDto>>> Handle(
        GetRecentChangesQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Fetching recent changes for competitor {CompetitorId}, minScore={MinScore}",
            request.CompetitorId, request.MinScore);

        var events = await _repo.ListByCompetitorAsync(
            request.CompetitorId, request.From, request.To, request.MinScore, ct);

        _logger.LogTrace("Retrieved {Count} recent change events", events.Count);

        var result = events.Select(e => new ChangeEventDto(
            e.Id, e.SourceId, e.DetectedAt, e.DiffSummary,
            e.SignificanceScore, e.UserFeedback.ToString())).ToList();

        _logger.LogInformation("Returning {Count} recent changes for competitor {CompetitorId}",
            result.Count, request.CompetitorId);
        return Result<List<ChangeEventDto>>.Success(result);
    }
}
