namespace Rivalscope.Domain.Entities;

public class BattlecardVersion
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid BattlecardId { get; private set; }
    public int Version { get; private set; }
    public string SectionsJson { get; private set; } = string.Empty;
    public DateTime CreatedOn { get; private set; } = DateTime.UtcNow;

    private BattlecardVersion() { }

    public BattlecardVersion(Guid battlecardId, int version, string sectionsJson)
    {
        BattlecardId = battlecardId;
        Version = version;
        SectionsJson = sectionsJson;
    }
}
