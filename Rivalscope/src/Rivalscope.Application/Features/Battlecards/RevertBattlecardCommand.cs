using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.Battlecards;

public record RevertBattlecardCommand(
    Guid CompetitorId, Guid TeamId, Guid? PreviousVersionId
) : IRequest<Result<BattlecardResponse>>;

public class RevertBattlecardHandler
    : IRequestHandler<RevertBattlecardCommand, Result<BattlecardResponse>>
{
    private readonly IBattlecardRepository _repo;
    private readonly ILogger<RevertBattlecardHandler> _logger;

    public RevertBattlecardHandler(IBattlecardRepository repo, ILogger<RevertBattlecardHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<BattlecardResponse>> Handle(RevertBattlecardCommand request,
        CancellationToken ct)
    {
        _logger.LogDebug("Reverting battlecard for competitor {CompetitorId} to version {PreviousVersionId}",
            request.CompetitorId, request.PreviousVersionId);

        var battlecard = await _repo.GetByCompetitorAsync(request.CompetitorId, ct);
        if (battlecard is null)
        {
            _logger.LogWarning("Battlecard not found for competitor {CompetitorId}", request.CompetitorId);
            return Result<BattlecardResponse>.Failure("Battlecard not found");
        }

        _logger.LogTrace("Current battlecard version: {Version}, reverting to previous", battlecard.Version);
        battlecard.RevertTo(request.PreviousVersionId);
        await _repo.UpdateAsync(battlecard, ct);

        _logger.LogInformation("Battlecard {BattlecardId} reverted to version {Version}", battlecard.Id, battlecard.Version);
        return Result<BattlecardResponse>.Success(
            new BattlecardResponse(battlecard.Id, battlecard.Version, battlecard.LastUpdatedAt));
    }
}
