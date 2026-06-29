using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Rivalscope.Infrastructure.Persistence;

public static class MultiTenantFilter
{
    public static void ApplyTenantFilter<TEntity>(EntityTypeBuilder<TEntity> builder,
        string propertyName) where TEntity : class
    {
        builder.Property<Guid>(propertyName).IsRequired();
        builder.HasIndex(propertyName);
    }
}
