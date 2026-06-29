namespace Rivalscope.Infrastructure.Persistence;

public class AuditLog
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public Guid UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string? Payload { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
