using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.SourceRegistry;

public record RemoveSourceCommand(Guid CompetitorId, Guid SourceId) : IRequest<Result>;

public class RemoveSourceHandler : IRequestHandler<RemoveSourceCommand, Result>
{
    private readonly ICompetitorRepository _repo;
    private readonly ILogger<RemoveSourceHandler> _logger;

    public RemoveSourceHandler(ICompetitorRepository repo, ILogger<RemoveSourceHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result> Handle(RemoveSourceCommand request, CancellationToken ct)
    {
        _logger.LogDebug("Removing (archiving) source {SourceId} for competitor {CompetitorId}", request.SourceId, request.CompetitorId);

        var competitor = await _repo.GetByIdAsync(request.CompetitorId, ct);
        if (competitor is null)
        {
            _logger.LogWarning("Competitor {CompetitorId} not found for removing source", request.CompetitorId);
            return Result.Failure("Competitor not found");
        }

        var source = competitor.Sources.FirstOrDefault(s => s.Id == request.SourceId);
        if (source is null)
        {
            _logger.LogWarning("Source {SourceId} not found for competitor {CompetitorId}", request.SourceId, request.CompetitorId);
            return Result.Failure("Source not found");
        }

        _logger.LogTrace("Transitioning source {SourceId} to Archived", source.Id);
        source.TransitionTo(LifecycleState.Archived);
        await _repo.UpdateAsync(competitor, ct);

        _logger.LogInformation("Source {SourceId} archived for competitor {CompetitorId}", request.SourceId, request.CompetitorId);
        return Result.Success();
    }
}
