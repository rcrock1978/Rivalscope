using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Features.ChangeDetection;

namespace Rivalscope.Infrastructure.Messaging;

public class ChangeScoredHandler : INotificationHandler<ChangeScoredNotification>
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<ChangeScoredHandler> _logger;

    public ChangeScoredHandler(IPublishEndpoint publishEndpoint, ILogger<ChangeScoredHandler> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Handle(ChangeScoredNotification notification, CancellationToken ct)
    {
        _logger.LogInformation("Handling ChangeScoredNotification: ChangeEventId={ChangeEventId}, Score={Score:P0}, SourceId={SourceId}",
            notification.ChangeEventId, notification.SignificanceScore, notification.SourceId);

        var integrationEvent = new ChangeDetectedIntegrationEvent(
            EventId: Guid.NewGuid(),
            ChangeEventId: notification.ChangeEventId,
            SourceId: notification.SourceId,
            CompetitorId: notification.CompetitorId,
            TeamId: notification.TeamId,
            DiffSummary: notification.DiffSummary ?? string.Empty,
            SignificanceScore: notification.SignificanceScore,
            DetectedAt: notification.DetectedAt);

        await _publishEndpoint.Publish(integrationEvent, ct);
        _logger.LogDebug("Published ChangeDetectedIntegrationEvent for ChangeEvent {ChangeEventId}",
            notification.ChangeEventId);
    }
}
