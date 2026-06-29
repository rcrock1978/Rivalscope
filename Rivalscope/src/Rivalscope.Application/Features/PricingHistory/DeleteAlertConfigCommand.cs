using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.PricingHistory;

public record DeleteAlertConfigCommand(Guid CompetitorId, Guid UserId) : IRequest<Result>;

public class DeleteAlertConfigHandler : IRequestHandler<DeleteAlertConfigCommand, Result>
{
    private readonly IAlertConfigRepository _repo;
    private readonly ILogger<DeleteAlertConfigHandler> _logger;

    public DeleteAlertConfigHandler(IAlertConfigRepository repo, ILogger<DeleteAlertConfigHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result> Handle(DeleteAlertConfigCommand request, CancellationToken ct)
    {
        _logger.LogDebug("Deleting alert config for user {UserId}, competitor {CompetitorId}",
            request.UserId, request.CompetitorId);

        var config = await _repo.GetByUserAndCompetitorAsync(request.UserId, request.CompetitorId, ct);
        if (config is null)
        {
            _logger.LogWarning("Alert config not found for user {UserId}, competitor {CompetitorId}",
                request.UserId, request.CompetitorId);
            return Result.Failure("Alert config not found");
        }

        await _repo.DeleteAsync(config.Id, ct);

        _logger.LogInformation("Alert config {ConfigId} deleted for user {UserId}, competitor {CompetitorId}",
            config.Id, request.UserId, request.CompetitorId);
        return Result.Success();
    }
}
