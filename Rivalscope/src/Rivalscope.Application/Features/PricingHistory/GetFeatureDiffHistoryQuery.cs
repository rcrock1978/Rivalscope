using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.PricingHistory;

public record GetFeatureDiffHistoryQuery(
    Guid CompetitorId, DateTime? From, DateTime? To
) : IRequest<Result<List<FeatureChangeDto>>>;

public record FeatureChangeDto(
    Guid Id, DateTime DetectedAt, string Feature, string? OldValue, string? NewValue);

public class GetFeatureDiffHistoryHandler
    : IRequestHandler<GetFeatureDiffHistoryQuery, Result<List<FeatureChangeDto>>>
{
    private readonly IChangeEventRepository _repo;
    private readonly ILogger<GetFeatureDiffHistoryHandler> _logger;

    public GetFeatureDiffHistoryHandler(IChangeEventRepository repo, ILogger<GetFeatureDiffHistoryHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<List<FeatureChangeDto>>> Handle(
        GetFeatureDiffHistoryQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Fetching feature diff history for competitor {CompetitorId}, range {From} to {To}",
            request.CompetitorId, request.From, request.To);

        var events = await _repo.ListByCompetitorAsync(
            request.CompetitorId, request.From, request.To, ct: ct);

        _logger.LogTrace("Retrieved {Count} feature change events", events.Count);

        var result = events.Select(e => new FeatureChangeDto(
            e.Id, e.DetectedAt,
            e.DiffSummary?.Split('\n').FirstOrDefault()?.Replace("Modified: ", "") ?? "unknown",
            e.PreviousContent?[..Math.Min(200, e.PreviousContent.Length)],
            e.CurrentContent?[..Math.Min(200, e.CurrentContent.Length)])).ToList();

        _logger.LogInformation("Returning {Count} feature diff entries for competitor {CompetitorId}",
            result.Count, request.CompetitorId);
        return Result<List<FeatureChangeDto>>.Success(result);
    }
}
