namespace Rivalscope.Application.Features.Briefings;

public record BriefingGeneratedIntegrationEvent(
    Guid EventId,
    Guid BriefingId,
    Guid CompetitorId,
    Guid TeamId,
    string Title,
    int ChangeCount,
    DateTime GeneratedAt
);
