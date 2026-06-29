namespace Rivalscope.Domain.Entities;

public enum SourceType { WebPage, RssFeed, SocialProfile, ApiEndpoint }
public enum HealthStatus { Unknown, Healthy, Degraded, Failed }

public class Source : AuditableEntity, ITenantScoped
{
    public Guid CompetitorId { get; private set; }
    public Guid TeamId { get; private set; }
    public string Url { get; private set; } = string.Empty;
    public SourceType Type { get; private set; }
    public TimeSpan FetchInterval { get; private set; } = TimeSpan.FromHours(6);
    public LifecycleState LifecycleState { get; private set; } = LifecycleState.Draft;
    public HealthStatus Health { get; private set; } = HealthStatus.Unknown;
    public DateTime? LastCheckedAt { get; private set; }
    public string? LastContentHash { get; private set; }
    public string? LastContentText { get; private set; }

    private Source() { }

    public Source(Guid competitorId, Guid teamId, string url, SourceType type,
        TimeSpan? fetchInterval = null)
    {
        CompetitorId = competitorId;
        TeamId = teamId;
        Url = url;
        Type = type;
        if (fetchInterval.HasValue) FetchInterval = fetchInterval.Value;
    }

    public void TransitionTo(LifecycleState target) => LifecycleState = target;
    public void SetHealth(HealthStatus status) => Health = status;

    public void SetContent(string content, string hash)
    {
        LastContentText = content;
        LastContentHash = hash;
        LastCheckedAt = DateTime.UtcNow;
    }

    public void UpdateUrl(string url) => Url = url;
    public void UpdateType(SourceType type) => Type = type;
    public void UpdateFetchInterval(TimeSpan interval) => FetchInterval = interval;
}
