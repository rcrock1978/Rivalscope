using MediatR;

namespace Rivalscope.Application.Features.ChangeDetection;

public record ChangeScoredNotification(
    Guid ChangeEventId,
    Guid SourceId,
    Guid CompetitorId,
    Guid TeamId,
    string? DiffSummary,
    double SignificanceScore,
    DateTime DetectedAt
) : INotification;
