using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Infrastructure.Persistence;

public class AuditInterceptor : SaveChangesInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditInterceptor> _logger;

    public AuditInterceptor(IHttpContextAccessor httpContextAccessor, ILogger<AuditInterceptor> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        WriteAuditLog(eventData.Context);
        UpdateTimestamps(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken ct = default)
    {
        WriteAuditLog(eventData.Context);
        UpdateTimestamps(eventData.Context);
        return base.SavingChangesAsync(eventData, result, ct);
    }

    private void WriteAuditLog(DbContext? context)
    {
        if (context is null) return;
        if (!(context is RivalscopeDbContext db)) return;

        var userId = GetUserId();
        var now = DateTime.UtcNow;
        var auditCount = 0;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.Entity is AuditLog) continue;

            string? action = entry.State switch
            {
                EntityState.Added => "Created",
                EntityState.Modified => "Updated",
                EntityState.Deleted => "Deleted",
                _ => null
            };

            if (action is null) continue;

            var entityType = entry.Entity.GetType().Name;
            var entityId = entry.Property("Id")?.CurrentValue?.ToString();
            if (entityId is null) continue;

            Guid teamId = Guid.Empty;
            if (entry.Entity is ITenantScoped scoped)
                teamId = scoped.TeamId;

            var payload = entry.State == EntityState.Modified
                ? BuildModifiedPayload(entry)
                : entry.State == EntityState.Added
                    ? JsonSerializer.Serialize(entry.CurrentValues.ToObject())
                    : null;

            db.AuditLogs.Add(new AuditLog
            {
                Id = Guid.NewGuid(),
                TeamId = teamId,
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = Guid.Parse(entityId),
                Payload = payload,
                CreatedOn = now
            });
            auditCount++;
        }

        if (auditCount > 0)
        {
            _logger.LogInformation("Created {AuditCount} audit log entries for user {UserId}", auditCount, userId);
        }
    }

    private static string? BuildModifiedPayload(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        var changes = new Dictionary<string, object>();

        foreach (var prop in entry.Properties)
        {
            if (prop.IsModified && prop.Metadata.Name != "UpdatedOn")
            {
                changes[prop.Metadata.Name] = new
                {
                    Old = prop.OriginalValue,
                    New = prop.CurrentValue
                };
            }
        }

        return changes.Count > 0 ? JsonSerializer.Serialize(changes) : null;
    }

    private static void UpdateTimestamps(DbContext? context)
    {
        if (context is null) return;
        var now = DateTime.UtcNow;
        foreach (var entry in context.ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedOn = now;
                entry.Entity.UpdatedOn = now;
            }
            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedOn = now;
        }
    }

    private Guid GetUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null) return Guid.Empty;

        var sub = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                  ?? httpContext.User.FindFirst("sub")?.Value;
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}
