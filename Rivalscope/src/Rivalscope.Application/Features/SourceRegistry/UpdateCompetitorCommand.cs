using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.SourceRegistry;

public record UpdateCompetitorCommand(
    Guid Id, string Name, string? Description
) : IRequest<Result<CompetitorResponse>>
{
    public Guid TeamId { get; init; }
}

public class UpdateCompetitorHandler : IRequestHandler<UpdateCompetitorCommand, Result<CompetitorResponse>>
{
    private readonly ICompetitorRepository _repo;
    private readonly ILogger<UpdateCompetitorHandler> _logger;

    public UpdateCompetitorHandler(ICompetitorRepository repo, ILogger<UpdateCompetitorHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<CompetitorResponse>> Handle(
        UpdateCompetitorCommand request, CancellationToken ct)
    {
        _logger.LogDebug("Updating competitor {CompetitorId} to name={Name}", request.Id, request.Name);

        var competitor = await _repo.GetByIdAsync(request.Id, ct);
        if (competitor is null)
        {
            _logger.LogWarning("Competitor {CompetitorId} not found for update", request.Id);
            return Result<CompetitorResponse>.Failure("Competitor not found");
        }

        if (competitor.TeamId != request.TeamId)
        {
            _logger.LogWarning("Forbidden update attempt on competitor {CompetitorId} by team {TeamId}", request.Id, request.TeamId);
            return Result<CompetitorResponse>.Failure("Forbidden");
        }

        _logger.LogTrace("Updating details: name from '{OldName}' to '{NewName}'", competitor.Name, request.Name);
        competitor.UpdateDetails(request.Name, request.Description);

        await _repo.UpdateAsync(competitor, ct);

        _logger.LogInformation("Competitor {CompetitorId} updated successfully", competitor.Id);
        return Result<CompetitorResponse>.Success(new CompetitorResponse(
            competitor.Id, competitor.Name,
            competitor.LifecycleState.ToString(), competitor.CreatedOn));
    }
}
