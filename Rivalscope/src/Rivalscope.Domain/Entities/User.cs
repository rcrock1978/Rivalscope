namespace Rivalscope.Domain.Entities;

public enum UserRole { Admin, Editor, Viewer }

public class User : AuditableEntity, ITenantScoped
{
    public Guid TeamId { get; private set; }
    public string ExternalId { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }

    private User() { }

    public User(Guid teamId, string externalId, string email, UserRole role)
    {
        TeamId = teamId;
        ExternalId = externalId;
        Email = email;
        Role = role;
    }
}
