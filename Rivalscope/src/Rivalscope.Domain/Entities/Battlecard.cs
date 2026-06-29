namespace Rivalscope.Domain.Entities;

public class Battlecard : AuditableEntity, ITenantScoped
{
    public Guid TeamId { get; private set; }
    public Guid CompetitorId { get; private set; }
    public int Version { get; private set; } = 1;
    public string SectionsJson { get; private set; } = "{}";
    public DateTime LastUpdatedAt { get; private set; }
    public Guid? PreviousVersionId { get; private set; }

    private readonly List<BattlecardVersion> _versions = new();
    public IReadOnlyCollection<BattlecardVersion> Versions => _versions.AsReadOnly();

    private Battlecard() { }

    public Battlecard(Guid teamId, Guid competitorId)
    {
        TeamId = teamId;
        CompetitorId = competitorId;
        LastUpdatedAt = DateTime.UtcNow;
    }

    public void Update(string sectionsJson)
    {
        _versions.Add(new BattlecardVersion(Id, Version, SectionsJson));
        PreviousVersionId = Id;
        SectionsJson = sectionsJson;
        Version++;
        LastUpdatedAt = DateTime.UtcNow;
    }

    public void RevertTo(Guid? previousVersionId)
    {
        if (previousVersionId is null) return;

        var version = _versions.LastOrDefault(v => v.Id == previousVersionId);
        if (version is not null)
        {
            _versions.Add(new BattlecardVersion(Id, Version, SectionsJson));
            SectionsJson = version.SectionsJson;
            Version++;
            LastUpdatedAt = DateTime.UtcNow;
        }

        PreviousVersionId = previousVersionId;
    }
}
