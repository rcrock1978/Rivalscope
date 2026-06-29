namespace Rivalscope.Domain.Entities;

public enum BriefingStatus { Generating, Complete, Failed }

public class Briefing : AuditableEntity, ITenantScoped
{
    public Guid TeamId { get; private set; }
    public Guid CompetitorId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Summary { get; private set; }
    public DateTime TimeRangeStart { get; private set; }
    public DateTime TimeRangeEnd { get; private set; }
    public BriefingStatus Status { get; private set; } = BriefingStatus.Generating;
    public DateTime? GeneratedAt { get; private set; }

    private Briefing() { }

    public Briefing(Guid teamId, Guid competitorId, string title,
        DateTime timeRangeStart, DateTime timeRangeEnd)
    {
        TeamId = teamId;
        CompetitorId = competitorId;
        Title = title;
        TimeRangeStart = timeRangeStart;
        TimeRangeEnd = timeRangeEnd;
    }

    public void Complete(string summary)
    {
        Summary = summary;
        Status = BriefingStatus.Complete;
        GeneratedAt = DateTime.UtcNow;
    }

    public void MarkFailed()
    {
        Status = BriefingStatus.Failed;
        GeneratedAt = DateTime.UtcNow;
    }
}
