namespace Rivalscope.Domain.Entities;

public enum DigestSchedule { Realtime, DailyDigest, WeeklyDigest }

public class AlertConfig : AuditableEntity
{
    public Guid UserId { get; private set; }
    public Guid CompetitorId { get; private set; }
    public string ChannelsJson { get; private set; } = "[]";
    public DigestSchedule DigestSchedule { get; private set; } = DigestSchedule.Realtime;
    public TimeOnly? QuietHoursStart { get; private set; }
    public TimeOnly? QuietHoursEnd { get; private set; }
    public double MinSignificance { get; private set; } = 0.3;
    public bool Enabled { get; private set; } = true;

    private AlertConfig() { }

    public AlertConfig(Guid userId, Guid competitorId)
    {
        UserId = userId;
        CompetitorId = competitorId;
    }

    public void UpdateSettings(string channelsJson, double minSignificance, bool enabled)
    {
        ChannelsJson = channelsJson;
        MinSignificance = minSignificance;
        Enabled = enabled;
    }
}
