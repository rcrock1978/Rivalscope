using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.PricingHistory;

public record SetAlertConfigCommand(
    Guid CompetitorId, string ChannelsJson, string DigestSchedule,
    double MinSignificance, bool Enabled
) : IRequest<Result<AlertConfigDto>>
{
    public Guid UserId { get; init; }
}

public class SetAlertConfigHandler : IRequestHandler<SetAlertConfigCommand, Result<AlertConfigDto>>
{
    private readonly IAlertConfigRepository _repo;
    private readonly ILogger<SetAlertConfigHandler> _logger;

    public SetAlertConfigHandler(IAlertConfigRepository repo, ILogger<SetAlertConfigHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<AlertConfigDto>> Handle(
        SetAlertConfigCommand request, CancellationToken ct)
    {
        _logger.LogDebug("Setting alert config for user {UserId}, competitor {CompetitorId}",
            request.UserId, request.CompetitorId);

        var existing = await _repo.GetByUserAndCompetitorAsync(request.UserId, request.CompetitorId, ct);

        if (existing is not null)
        {
            _logger.LogTrace("Existing alert config {ConfigId} found, updating settings", existing.Id);
            existing.UpdateSettings(request.ChannelsJson, request.MinSignificance, request.Enabled);
            await _repo.UpdateAsync(existing, ct);
        }
        else
        {
            _logger.LogTrace("No existing alert config found, creating new one");
            existing = new AlertConfig(request.UserId, request.CompetitorId);
            existing.UpdateSettings(request.ChannelsJson, request.MinSignificance, request.Enabled);
            await _repo.AddAsync(existing, ct);
        }

        _logger.LogInformation("Alert config {ConfigId} set for user {UserId}, competitor {CompetitorId}",
            existing.Id, request.UserId, request.CompetitorId);
        return Result<AlertConfigDto>.Success(new AlertConfigDto(
            existing.Id, existing.CompetitorId, existing.ChannelsJson,
            existing.DigestSchedule.ToString(), existing.MinSignificance, existing.Enabled));
    }
}
