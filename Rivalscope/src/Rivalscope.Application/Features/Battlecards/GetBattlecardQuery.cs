using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.Battlecards;

public record GetBattlecardQuery(Guid CompetitorId) : IRequest<Result<BattlecardDetailResponse>>;

public record BattlecardDetailResponse(
    Guid Id, int Version, string SectionsJson, DateTime LastUpdatedAt,
    Guid? PreviousVersionId);

public class GetBattlecardHandler : IRequestHandler<GetBattlecardQuery, Result<BattlecardDetailResponse>>
{
    private readonly IBattlecardRepository _repo;
    private readonly ILogger<GetBattlecardHandler> _logger;

    public GetBattlecardHandler(IBattlecardRepository repo, ILogger<GetBattlecardHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<BattlecardDetailResponse>> Handle(
        GetBattlecardQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Fetching battlecard for competitor {CompetitorId}", request.CompetitorId);

        var battlecard = await _repo.GetByCompetitorAsync(request.CompetitorId, ct);
        if (battlecard is null)
        {
            _logger.LogWarning("Battlecard not found for competitor {CompetitorId}", request.CompetitorId);
            return Result<BattlecardDetailResponse>.Failure("Battlecard not found");
        }

        _logger.LogInformation("Returning battlecard {BattlecardId} v{Version} for competitor {CompetitorId}",
            battlecard.Id, battlecard.Version, request.CompetitorId);
        return Result<BattlecardDetailResponse>.Success(new BattlecardDetailResponse(
            battlecard.Id, battlecard.Version, battlecard.SectionsJson,
            battlecard.LastUpdatedAt, battlecard.PreviousVersionId));
    }
}
