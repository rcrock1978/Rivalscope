using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.SourceRegistry;

public record RemoveCompetitorCommand(Guid Id) : IRequest<Result>;

public class RemoveCompetitorHandler : IRequestHandler<RemoveCompetitorCommand, Result>
{
    private readonly ICompetitorRepository _repo;
    private readonly ILogger<RemoveCompetitorHandler> _logger;

    public RemoveCompetitorHandler(ICompetitorRepository repo, ILogger<RemoveCompetitorHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result> Handle(RemoveCompetitorCommand request, CancellationToken ct)
    {
        _logger.LogDebug("Removing competitor {CompetitorId}", request.Id);

        var competitor = await _repo.GetByIdAsync(request.Id, ct);
        if (competitor is null)
        {
            _logger.LogWarning("Competitor {CompetitorId} not found for removal", request.Id);
            return Result.Failure("Competitor not found");
        }

        await _repo.DeleteAsync(request.Id, ct);

        _logger.LogInformation("Competitor {CompetitorId} removed", request.Id);
        return Result.Success();
    }
}
