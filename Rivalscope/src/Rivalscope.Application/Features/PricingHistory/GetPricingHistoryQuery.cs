using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.PricingHistory;

public record GetPricingHistoryQuery(
    Guid CompetitorId, DateTime? From, DateTime? To
) : IRequest<Result<List<PricingChangeDto>>>;

public record PricingChangeDto(
    Guid Id, DateTime DetectedAt, string? DiffSummary, double SignificanceScore);

public class GetPricingHistoryHandler
    : IRequestHandler<GetPricingHistoryQuery, Result<List<PricingChangeDto>>>
{
    private readonly IChangeEventRepository _repo;
    private readonly ILogger<GetPricingHistoryHandler> _logger;

    public GetPricingHistoryHandler(IChangeEventRepository repo, ILogger<GetPricingHistoryHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<List<PricingChangeDto>>> Handle(
        GetPricingHistoryQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Fetching pricing history for competitor {CompetitorId}, range {From} to {To}",
            request.CompetitorId, request.From, request.To);

        var events = await _repo.ListByCompetitorAsync(
            request.CompetitorId, request.From, request.To, minScore: 0, ct);

        _logger.LogTrace("Retrieved {Count} pricing change events", events.Count);

        var result = events.Select(e => new PricingChangeDto(
            e.Id, e.DetectedAt, e.DiffSummary, e.SignificanceScore)).ToList();

        _logger.LogInformation("Returning {Count} pricing history entries for competitor {CompetitorId}",
            result.Count, request.CompetitorId);
        return Result<List<PricingChangeDto>>.Success(result);
    }
}
