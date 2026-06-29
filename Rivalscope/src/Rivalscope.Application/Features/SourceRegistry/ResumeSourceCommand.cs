using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.SourceRegistry;

public record ResumeSourceCommand(Guid CompetitorId, Guid SourceId) : IRequest<Result<SourceResponse>>;

public class ResumeSourceHandler : IRequestHandler<ResumeSourceCommand, Result<SourceResponse>>
{
    private readonly ICompetitorRepository _repo;
    private readonly ILogger<ResumeSourceHandler> _logger;

    public ResumeSourceHandler(ICompetitorRepository repo, ILogger<ResumeSourceHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<SourceResponse>> Handle(
        ResumeSourceCommand request, CancellationToken ct)
    {
        _logger.LogDebug("Resuming source {SourceId} for competitor {CompetitorId}", request.SourceId, request.CompetitorId);

        var competitor = await _repo.GetByIdAsync(request.CompetitorId, ct);
        if (competitor is null)
        {
            _logger.LogWarning("Competitor {CompetitorId} not found for resuming source", request.CompetitorId);
            return Result<SourceResponse>.Failure("Competitor not found");
        }

        var source = competitor.Sources.FirstOrDefault(s => s.Id == request.SourceId);
        if (source is null)
        {
            _logger.LogWarning("Source {SourceId} not found for competitor {CompetitorId}", request.SourceId, request.CompetitorId);
            return Result<SourceResponse>.Failure("Source not found");
        }

        _logger.LogTrace("Transitioning source {SourceId} to Active", source.Id);
        source.TransitionTo(LifecycleState.Active);
        await _repo.UpdateAsync(competitor, ct);

        _logger.LogInformation("Source {SourceId} resumed for competitor {CompetitorId}", request.SourceId, request.CompetitorId);
        return Result<SourceResponse>.Success(new SourceResponse(
            source.Id, source.Url, source.Type.ToString(),
            source.LifecycleState.ToString(), source.Health.ToString(),
            source.LastCheckedAt));
    }
}
