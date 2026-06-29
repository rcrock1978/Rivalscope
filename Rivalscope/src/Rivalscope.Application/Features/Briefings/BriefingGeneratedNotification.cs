using MediatR;

namespace Rivalscope.Application.Features.Briefings;

public record BriefingGeneratedNotification(
    Guid BriefingId,
    Guid CompetitorId,
    Guid TeamId,
    string Title,
    int ChangeCount,
    DateTime GeneratedAt
) : INotification;
