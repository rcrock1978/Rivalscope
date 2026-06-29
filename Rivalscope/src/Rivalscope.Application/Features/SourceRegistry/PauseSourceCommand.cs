using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.SourceRegistry;

public record PauseSourceCommand(Guid CompetitorId, Guid SourceId) : IRequest<Result<SourceResponse>>;

public class PauseSourceHandler : IRequestHandler<PauseSourceCommand, Result<SourceResponse>>
{
    private readonly ICompetitorRepository _repo;
    private readonly ILogger<PauseSourceHandler> _logger;

    public PauseSourceHandler(ICompetitorRepository repo, ILogger<PauseSourceHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<SourceResponse>> Handle(
        PauseSourceCommand request, CancellationToken ct)
    {
        _logger.LogDebug("Pausing source {SourceId} for competitor {CompetitorId}", request.SourceId, request.CompetitorId);

        var competitor = await _repo.GetByIdAsync(request.CompetitorId, ct);
        if (competitor is null)
        {
            _logger.LogWarning("Competitor {CompetitorId} not found for pausing source", request.CompetitorId);
            return Result<SourceResponse>.Failure("Competitor not found");
        }

        var source = competitor.Sources.FirstOrDefault(s => s.Id == request.SourceId);
        if (source is null)
        {
            _logger.LogWarning("Source {SourceId} not found for competitor {CompetitorId}", request.SourceId, request.CompetitorId);
            return Result<SourceResponse>.Failure("Source not found");
        }

        _logger.LogTrace("Transitioning source {SourceId} to Paused", source.Id);
        source.TransitionTo(LifecycleState.Paused);
        await _repo.UpdateAsync(competitor, ct);

        _logger.LogInformation("Source {SourceId} paused for competitor {CompetitorId}", request.SourceId, request.CompetitorId);
        return Result<SourceResponse>.Success(new SourceResponse(
            source.Id, source.Url, source.Type.ToString(),
            source.LifecycleState.ToString(), source.Health.ToString(),
            source.LastCheckedAt));
    }
}
