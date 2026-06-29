namespace Rivalscope.Domain.Entities;

public enum FeedbackState { Unset, Relevant, Irrelevant }

public class ChangeEvent : AuditableEntity, ITenantScoped
{
    public Guid SourceId { get; private set; }
    public Guid CompetitorId { get; private set; }
    public Guid TeamId { get; private set; }
    public DateTime DetectedAt { get; private set; }
    public string? PreviousContent { get; private set; }
    public string? CurrentContent { get; private set; }
    public string? DiffSummary { get; private set; }
    public double SignificanceScore { get; private set; }
    public FeedbackState UserFeedback { get; private set; } = FeedbackState.Unset;

    private ChangeEvent() { }

    public ChangeEvent(Guid sourceId, Guid competitorId, Guid teamId,
        string? previousContent, string? currentContent, string? diffSummary,
        double significanceScore)
    {
        SourceId = sourceId;
        CompetitorId = competitorId;
        TeamId = teamId;
        DetectedAt = DateTime.UtcNow;
        PreviousContent = previousContent;
        CurrentContent = currentContent;
        DiffSummary = diffSummary;
        SignificanceScore = significanceScore;
    }

    public void SetFeedback(FeedbackState feedback) => UserFeedback = feedback;
}
