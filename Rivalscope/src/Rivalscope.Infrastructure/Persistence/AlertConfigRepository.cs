using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Infrastructure.Persistence;

public class AlertConfigRepository : IAlertConfigRepository
{
    private readonly RivalscopeDbContext _db;
    private readonly ILogger<AlertConfigRepository> _logger;

    public AlertConfigRepository(RivalscopeDbContext db, ILogger<AlertConfigRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<List<AlertConfig>> ListByTeamAsync(Guid teamId, CancellationToken ct = default)
    {
        _logger.LogDebug("Listing alert configs for team {TeamId}", teamId);
        var userIds = await _db.Users
            .Where(u => u.TeamId == teamId)
            .Select(u => u.Id)
            .ToListAsync(ct);

        var results = await _db.AlertConfigs
            .Where(a => userIds.Contains(a.UserId) && a.Enabled)
            .ToListAsync(ct);
        _logger.LogDebug("Found {Count} alert configs for team {TeamId}", results.Count, teamId);
        return results;
    }

    public async Task<AlertConfig?> GetByUserAndCompetitorAsync(Guid userId, Guid competitorId, CancellationToken ct = default)
    {
        _logger.LogDebug("Getting alert config for user {UserId} competitor {CompetitorId}", userId, competitorId);
        var result = await _db.AlertConfigs
            .FirstOrDefaultAsync(a => a.UserId == userId && a.CompetitorId == competitorId, ct);
        _logger.LogDebug("Alert config for user {UserId} competitor {CompetitorId} {Found}",
            userId, competitorId, result is not null ? "found" : "not found");
        return result;
    }

    public async Task AddAsync(AlertConfig config, CancellationToken ct = default)
    {
        _logger.LogInformation("Adding alert config for user {UserId} competitor {CompetitorId}",
            config.UserId, config.CompetitorId);
        await _db.AlertConfigs.AddAsync(config, ct);
        await _db.SaveChangesAsync(ct);
        _logger.LogDebug("Added alert config {AlertConfigId}", config.Id);
    }

    public async Task UpdateAsync(AlertConfig config, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating alert config {AlertConfigId} for user {UserId}", config.Id, config.UserId);
        _db.AlertConfigs.Update(config);
        await _db.SaveChangesAsync(ct);
        _logger.LogDebug("Updated alert config {AlertConfigId}", config.Id);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        _logger.LogInformation("Deleting alert config {AlertConfigId}", id);
        var config = await _db.AlertConfigs.FindAsync(new object[] { id }, ct);
        if (config is not null)
        {
            _db.AlertConfigs.Remove(config);
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Deleted alert config {AlertConfigId}", id);
        }
        else
        {
            _logger.LogWarning("Alert config {AlertConfigId} not found for deletion", id);
        }
    }
}
