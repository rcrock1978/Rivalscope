using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.SourceRegistry;

public record RegisterCompetitorCommand(
    string Name,
    string? Description,
    List<SourceInput> Sources
) : IRequest<Result<CompetitorResponse>>
{
    public Guid TeamId { get; init; }
}

public record SourceInput(string Url, string Type, int? FetchIntervalHours);

public record CompetitorResponse(
    Guid Id, string Name, string LifecycleState, DateTime CreatedOn);

public class RegisterCompetitorHandler : IRequestHandler<RegisterCompetitorCommand, Result<CompetitorResponse>>
{
    private readonly ICompetitorRepository _repo;
    private readonly ILogger<RegisterCompetitorHandler> _logger;

    public RegisterCompetitorHandler(ICompetitorRepository repo, ILogger<RegisterCompetitorHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<CompetitorResponse>> Handle(RegisterCompetitorCommand request,
        CancellationToken ct)
    {
        _logger.LogDebug("Registering competitor {Name} with {SourceCount} sources for team {TeamId}",
            request.Name, request.Sources.Count, request.TeamId);

        var competitor = new Competitor(request.TeamId, request.Name, request.Description);

        foreach (var src in request.Sources)
        {
            _logger.LogTrace("Parsing source type {Type} for URL {Url}", src.Type, src.Url);

            if (!Enum.TryParse<SourceType>(src.Type, true, out var type))
            {
                _logger.LogWarning("Invalid source type {Type} for competitor {Name}", src.Type, request.Name);
                return Result<CompetitorResponse>.Failure($"Invalid source type: {src.Type}");
            }

            var fetchInterval = src.FetchIntervalHours.HasValue
                ? TimeSpan.FromHours(src.FetchIntervalHours.Value)
                : TimeSpan.FromHours(6);

            _logger.LogTrace("Creating source: Url={Url}, Type={Type}, FetchInterval={Interval}h",
                src.Url, type, fetchInterval.TotalHours);

            var source = new Source(
                competitor.Id, request.TeamId, src.Url, type,
                src.FetchIntervalHours.HasValue
                    ? TimeSpan.FromHours(src.FetchIntervalHours.Value) : null);

            competitor.AddSource(source);
        }

        await _repo.AddAsync(competitor, ct);

        _logger.LogInformation("Competitor {Name} registered with Id {CompetitorId}, lifecycle {State}",
            competitor.Name, competitor.Id, competitor.LifecycleState);

        return Result<CompetitorResponse>.Success(new CompetitorResponse(
            competitor.Id, competitor.Name,
            competitor.LifecycleState.ToString(), competitor.CreatedOn));
    }
}
