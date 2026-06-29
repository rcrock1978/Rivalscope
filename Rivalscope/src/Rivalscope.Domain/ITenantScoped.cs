namespace Rivalscope.Domain.Entities;

public interface ITenantScoped
{
    Guid TeamId { get; }
}
