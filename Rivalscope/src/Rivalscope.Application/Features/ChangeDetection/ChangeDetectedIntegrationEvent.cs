namespace Rivalscope.Application.Features.ChangeDetection;

public record ChangeDetectedIntegrationEvent(
    Guid EventId,
    Guid ChangeEventId,
    Guid SourceId,
    Guid CompetitorId,
    Guid TeamId,
    string DiffSummary,
    double SignificanceScore,
    DateTime DetectedAt
);
