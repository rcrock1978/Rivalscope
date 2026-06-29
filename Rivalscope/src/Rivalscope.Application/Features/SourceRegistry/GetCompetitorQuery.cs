using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.SourceRegistry;

public record GetCompetitorQuery(Guid Id) : IRequest<Result<CompetitorDetailResponse>>;

public record CompetitorDetailResponse(
    Guid Id, string Name, string? Description, string LifecycleState,
    DateTime CreatedOn, List<SourceResponse> Sources);

public class GetCompetitorHandler : IRequestHandler<GetCompetitorQuery, Result<CompetitorDetailResponse>>
{
    private readonly ICompetitorRepository _repo;
    private readonly ILogger<GetCompetitorHandler> _logger;

    public GetCompetitorHandler(ICompetitorRepository repo, ILogger<GetCompetitorHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<CompetitorDetailResponse>> Handle(
        GetCompetitorQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Fetching competitor {CompetitorId}", request.Id);

        var competitor = await _repo.GetByIdAsync(request.Id, ct);
        if (competitor is null)
        {
            _logger.LogWarning("Competitor {CompetitorId} not found", request.Id);
            return Result<CompetitorDetailResponse>.Failure("Competitor not found");
        }

        _logger.LogTrace("Found competitor {Name} with {SourceCount} sources", competitor.Name, competitor.Sources.Count);

        var sources = competitor.Sources.Select(s => new SourceResponse(
            s.Id, s.Url, s.Type.ToString(), s.LifecycleState.ToString(),
            s.Health.ToString(), s.LastCheckedAt)).ToList();

        _logger.LogInformation("Returning details for competitor {Name} ({CompetitorId})", competitor.Name, competitor.Id);
        return Result<CompetitorDetailResponse>.Success(new CompetitorDetailResponse(
            competitor.Id, competitor.Name, competitor.Description,
            competitor.LifecycleState.ToString(), competitor.CreatedOn, sources));
    }
}
