namespace Rivalscope.Domain.Entities;

public class Team : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;

    private Team() { }

    public Team(string name, string slug)
    {
        Name = name;
        Slug = slug;
    }
}
