using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.SourceRegistry;

public record UpdateSourceCommand(
    Guid CompetitorId, Guid SourceId, string Url, string Type, int? FetchIntervalHours
) : IRequest<Result<SourceResponse>>;

public class UpdateSourceHandler : IRequestHandler<UpdateSourceCommand, Result<SourceResponse>>
{
    private readonly ICompetitorRepository _repo;
    private readonly ILogger<UpdateSourceHandler> _logger;

    public UpdateSourceHandler(ICompetitorRepository repo, ILogger<UpdateSourceHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<SourceResponse>> Handle(
        UpdateSourceCommand request, CancellationToken ct)
    {
        _logger.LogDebug("Updating source {SourceId} for competitor {CompetitorId}", request.SourceId, request.CompetitorId);

        var competitor = await _repo.GetByIdAsync(request.CompetitorId, ct);
        if (competitor is null)
        {
            _logger.LogWarning("Competitor {CompetitorId} not found for source update", request.CompetitorId);
            return Result<SourceResponse>.Failure("Competitor not found");
        }

        var source = competitor.Sources.FirstOrDefault(s => s.Id == request.SourceId);
        if (source is null)
        {
            _logger.LogWarning("Source {SourceId} not found for competitor {CompetitorId}", request.SourceId, request.CompetitorId);
            return Result<SourceResponse>.Failure("Source not found");
        }

        _logger.LogTrace("Parsing source type {Type}", request.Type);
        if (!Enum.TryParse<SourceType>(request.Type, true, out var type))
        {
            _logger.LogWarning("Invalid source type {Type}", request.Type);
            return Result<SourceResponse>.Failure($"Invalid source type: {request.Type}");
        }

        _logger.LogTrace("Updating source: Url={Url}, Type={Type}, FetchInterval={Interval}h",
            request.Url, type, request.FetchIntervalHours);
        source.UpdateUrl(request.Url);
        source.UpdateType(type);
        if (request.FetchIntervalHours.HasValue)
            source.UpdateFetchInterval(TimeSpan.FromHours(request.FetchIntervalHours.Value));

        await _repo.UpdateAsync(competitor, ct);

        _logger.LogInformation("Source {SourceId} for competitor {CompetitorId} updated", request.SourceId, request.CompetitorId);
        return Result<SourceResponse>.Success(new SourceResponse(
            source.Id, source.Url, source.Type.ToString(),
            source.LifecycleState.ToString(), source.Health.ToString(),
            source.LastCheckedAt));
    }
}
