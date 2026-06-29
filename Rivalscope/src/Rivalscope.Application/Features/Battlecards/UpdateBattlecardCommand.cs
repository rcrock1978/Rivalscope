using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.Battlecards;

public record UpdateBattlecardCommand(
    Guid CompetitorId, Guid TeamId, string SectionsJson
) : IRequest<Result<BattlecardResponse>>;

public record BattlecardResponse(Guid Id, int Version, DateTime LastUpdatedAt);

public class UpdateBattlecardHandler
    : IRequestHandler<UpdateBattlecardCommand, Result<BattlecardResponse>>
{
    private readonly IBattlecardRepository _repo;
    private readonly ILogger<UpdateBattlecardHandler> _logger;

    public UpdateBattlecardHandler(IBattlecardRepository repo, ILogger<UpdateBattlecardHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<BattlecardResponse>> Handle(UpdateBattlecardCommand request,
        CancellationToken ct)
    {
        _logger.LogDebug("Updating battlecard for competitor {CompetitorId}, team {TeamId}", request.CompetitorId, request.TeamId);

        var battlecard = await _repo.GetByCompetitorAsync(request.CompetitorId, ct);

        if (battlecard is null)
        {
            _logger.LogTrace("No existing battlecard found, creating new one");
            battlecard = new Battlecard(request.TeamId, request.CompetitorId);
            battlecard.Update(request.SectionsJson);
            await _repo.AddAsync(battlecard, ct);
            _logger.LogTrace("New battlecard {BattlecardId} created", battlecard.Id);
        }
        else
        {
            _logger.LogTrace("Existing battlecard {BattlecardId} found, updating", battlecard.Id);
            battlecard.Update(request.SectionsJson);
            await _repo.UpdateAsync(battlecard, ct);
        }

        _logger.LogInformation("Battlecard {BattlecardId} updated to version {Version}", battlecard.Id, battlecard.Version);
        return Result<BattlecardResponse>.Success(
            new BattlecardResponse(battlecard.Id, battlecard.Version, battlecard.LastUpdatedAt));
    }
}
