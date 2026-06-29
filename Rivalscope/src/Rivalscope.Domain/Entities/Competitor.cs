namespace Rivalscope.Domain.Entities;

public enum LifecycleState { Draft, Active, Paused, Archived }

public class Competitor : AuditableEntity, ITenantScoped
{
    public Guid TeamId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public LifecycleState LifecycleState { get; private set; } = LifecycleState.Draft;

    private readonly List<Source> _sources = new();
    public IReadOnlyCollection<Source> Sources => _sources.AsReadOnly();

    private Competitor() { }

    public Competitor(Guid teamId, string name, string? description)
    {
        TeamId = teamId;
        Name = name;
        Description = description;
    }

    public void AddSource(Source source) => _sources.Add(source);
    public void TransitionTo(LifecycleState target) => LifecycleState = target;

    public void UpdateDetails(string name, string? description)
    {
        Name = name;
        Description = description;
    }
}
