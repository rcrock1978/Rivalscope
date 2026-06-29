using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.Battlecards;

public record ListBattlecardVersionsQuery(Guid CompetitorId) : IRequest<Result<List<BattlecardVersionResponse>>>;

public record BattlecardVersionResponse(
    Guid Id, int Version, string SectionsJson, DateTime CreatedOn);

public class ListBattlecardVersionsHandler
    : IRequestHandler<ListBattlecardVersionsQuery, Result<List<BattlecardVersionResponse>>>
{
    private readonly IBattlecardRepository _repo;
    private readonly ILogger<ListBattlecardVersionsHandler> _logger;

    public ListBattlecardVersionsHandler(IBattlecardRepository repo, ILogger<ListBattlecardVersionsHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<List<BattlecardVersionResponse>>> Handle(
        ListBattlecardVersionsQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Listing battlecard versions for competitor {CompetitorId}", request.CompetitorId);

        var battlecard = await _repo.GetByCompetitorAsync(request.CompetitorId, ct);
        if (battlecard is null)
        {
            _logger.LogWarning("Battlecard not found for competitor {CompetitorId}", request.CompetitorId);
            return Result<List<BattlecardVersionResponse>>.Failure("Battlecard not found");
        }

        var versions = battlecard.Versions.Select(v => new BattlecardVersionResponse(
            v.Id, v.Version, v.SectionsJson, v.CreatedOn)).ToList();

        _logger.LogInformation("Returning {Count} versions for competitor {CompetitorId}", versions.Count, request.CompetitorId);
        return Result<List<BattlecardVersionResponse>>.Success(versions);
    }
}
