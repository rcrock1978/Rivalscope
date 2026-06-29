using Microsoft.EntityFrameworkCore;
using Rivalscope.Domain.Entities;
using Rivalscope.Infrastructure.Messaging;

namespace Rivalscope.Infrastructure.Persistence;

public class RivalscopeDbContext : DbContext
{
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Competitor> Competitors => Set<Competitor>();
    public DbSet<Source> Sources => Set<Source>();
    public DbSet<ChangeEvent> ChangeEvents => Set<ChangeEvent>();
    public DbSet<Briefing> Briefings => Set<Briefing>();
    public DbSet<Battlecard> Battlecards => Set<Battlecard>();
    public DbSet<BattlecardVersion> BattlecardVersions => Set<BattlecardVersion>();
    public DbSet<AlertConfig> AlertConfigs => Set<AlertConfig>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public RivalscopeDbContext(DbContextOptions<RivalscopeDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Name).HasMaxLength(200).IsRequired();
            e.Property(t => t.Slug).HasMaxLength(100).IsRequired();
            e.HasIndex(t => t.Slug).IsUnique();
        });

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.ExternalId).HasMaxLength(200).IsRequired();
            e.Property(u => u.Email).HasMaxLength(200).IsRequired();
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(u => u.ExternalId).IsUnique();
            e.HasIndex(u => new { u.TeamId, u.Email }).IsUnique();
        });

        modelBuilder.Entity<Competitor>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).HasMaxLength(200).IsRequired();
            e.Property(c => c.LifecycleState).HasConversion<string>().HasMaxLength(20);
            e.HasMany(c => c.Sources).WithOne().HasForeignKey(s => s.CompetitorId);
            MultiTenantFilter.ApplyTenantFilter<Competitor>(e, nameof(Competitor.TeamId));
        });

        modelBuilder.Entity<Source>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Url).HasMaxLength(2048).IsRequired();
            e.Property(s => s.Type).HasConversion<string>().HasMaxLength(20);
            e.Property(s => s.LifecycleState).HasConversion<string>().HasMaxLength(20);
            e.Property(s => s.Health).HasConversion<string>().HasMaxLength(20);
            MultiTenantFilter.ApplyTenantFilter<Source>(e, nameof(Source.TeamId));
        });

        modelBuilder.Entity<ChangeEvent>(e =>
        {
            e.HasKey(ce => ce.Id);
            e.Property(ce => ce.UserFeedback).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(ce => new { ce.CompetitorId, ce.DetectedAt });
            e.HasIndex(ce => ce.SignificanceScore);
            MultiTenantFilter.ApplyTenantFilter<ChangeEvent>(e, nameof(ChangeEvent.TeamId));
        });

        modelBuilder.Entity<Briefing>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
            MultiTenantFilter.ApplyTenantFilter<Briefing>(e, nameof(Briefing.TeamId));
        });

        modelBuilder.Entity<Battlecard>(e =>
        {
            e.HasKey(b => b.Id);
            e.HasMany<BattlecardVersion>(nameof(Battlecard.Versions))
                .WithOne().HasForeignKey(v => v.BattlecardId);
            MultiTenantFilter.ApplyTenantFilter<Battlecard>(e, nameof(Battlecard.TeamId));
        });

        modelBuilder.Entity<BattlecardVersion>(e =>
        {
            e.HasKey(v => v.Id);
            e.Property(v => v.SectionsJson).HasColumnType("text");
        });

        modelBuilder.Entity<AlertConfig>(e =>
        {
            e.HasKey(a => a.Id);
            e.HasIndex(a => new { a.UserId, a.CompetitorId }).IsUnique();
        });

        modelBuilder.Entity<OutboxMessage>(e =>
        {
            e.HasKey(o => o.Id);
            e.HasIndex(o => o.ProcessedOn);
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.HasKey(a => a.Id);
            e.HasIndex(a => a.TeamId);
        });
    }
}
