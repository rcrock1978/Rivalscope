using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Features.Briefings;

namespace Rivalscope.Infrastructure.Messaging;

public class BriefingGeneratedHandler : INotificationHandler<BriefingGeneratedNotification>
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<BriefingGeneratedHandler> _logger;

    public BriefingGeneratedHandler(IPublishEndpoint publishEndpoint, ILogger<BriefingGeneratedHandler> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Handle(BriefingGeneratedNotification notification, CancellationToken ct)
    {
        _logger.LogInformation("Handling BriefingGeneratedNotification: BriefingId={BriefingId}, CompetitorId={CompetitorId}, Title={Title}",
            notification.BriefingId, notification.CompetitorId, notification.Title);

        var integrationEvent = new BriefingGeneratedIntegrationEvent(
            EventId: Guid.NewGuid(),
            BriefingId: notification.BriefingId,
            CompetitorId: notification.CompetitorId,
            TeamId: notification.TeamId,
            Title: notification.Title,
            ChangeCount: notification.ChangeCount,
            GeneratedAt: notification.GeneratedAt);

        await _publishEndpoint.Publish(integrationEvent, ct);
        _logger.LogDebug("Published BriefingGeneratedIntegrationEvent for Briefing {BriefingId}",
            notification.BriefingId);
    }
}
