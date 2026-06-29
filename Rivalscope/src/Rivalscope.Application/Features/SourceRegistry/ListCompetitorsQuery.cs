using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.SourceRegistry;

public record ListCompetitorsQuery(Guid TeamId) : IRequest<Result<List<CompetitorListResponse>>>;

public record CompetitorListResponse(
    Guid Id, string Name, string? Description, string LifecycleState,
    DateTime CreatedOn, int SourceCount);

public record SourceResponse(
    Guid Id, string Url, string Type, string LifecycleState,
    string Health, DateTime? LastCheckedAt);

public class ListCompetitorsHandler : IRequestHandler<ListCompetitorsQuery, Result<List<CompetitorListResponse>>>
{
    private readonly ICompetitorRepository _repo;
    private readonly ILogger<ListCompetitorsHandler> _logger;

    public ListCompetitorsHandler(ICompetitorRepository repo, ILogger<ListCompetitorsHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<List<CompetitorListResponse>>> Handle(
        ListCompetitorsQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Listing competitors for team {TeamId}", request.TeamId);

        var competitors = await _repo.ListByTeamAsync(request.TeamId, ct);

        _logger.LogTrace("Retrieved {Count} competitors for team {TeamId}", competitors.Count, request.TeamId);

        var result = competitors.Select(c => new CompetitorListResponse(
            c.Id, c.Name, c.Description, c.LifecycleState.ToString(),
            c.CreatedOn, c.Sources.Count)).ToList();

        _logger.LogInformation("Listed {Count} competitors for team {TeamId}", result.Count, request.TeamId);
        return Result<List<CompetitorListResponse>>.Success(result);
    }
}
