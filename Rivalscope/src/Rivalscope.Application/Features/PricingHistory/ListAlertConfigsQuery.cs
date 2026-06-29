using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.PricingHistory;

public record ListAlertConfigsQuery(Guid TeamId, Guid UserId) : IRequest<Result<List<AlertConfigDto>>>;

public record AlertConfigDto(
    Guid Id, Guid CompetitorId, string ChannelsJson, string DigestSchedule,
    double MinSignificance, bool Enabled);

public class ListAlertConfigsHandler : IRequestHandler<ListAlertConfigsQuery, Result<List<AlertConfigDto>>>
{
    private readonly IAlertConfigRepository _repo;
    private readonly ILogger<ListAlertConfigsHandler> _logger;

    public ListAlertConfigsHandler(IAlertConfigRepository repo, ILogger<ListAlertConfigsHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<List<AlertConfigDto>>> Handle(
        ListAlertConfigsQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Listing alert configs for team {TeamId}, user {UserId}", request.TeamId, request.UserId);

        var configs = await _repo.ListByTeamAsync(request.TeamId, ct);

        _logger.LogTrace("Retrieved {Count} alert configs for team {TeamId}", configs.Count, request.TeamId);

        var result = configs.Select(c => new AlertConfigDto(
            c.Id, c.CompetitorId, c.ChannelsJson, c.DigestSchedule.ToString(),
            c.MinSignificance, c.Enabled)).ToList();

        _logger.LogInformation("Returning {Count} alert configs for team {TeamId}", result.Count, request.TeamId);
        return Result<List<AlertConfigDto>>.Success(result);
    }
}
