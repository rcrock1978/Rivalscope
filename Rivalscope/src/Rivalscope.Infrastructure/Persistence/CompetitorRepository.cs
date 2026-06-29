using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Infrastructure.Persistence;

public class CompetitorRepository : ICompetitorRepository
{
    private readonly RivalscopeDbContext _db;
    private readonly ILogger<CompetitorRepository> _logger;

    public CompetitorRepository(RivalscopeDbContext db, ILogger<CompetitorRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Competitor?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _logger.LogDebug("Getting competitor by ID: {CompetitorId}", id);
        var result = await _db.Set<Competitor>().Include(c => c.Sources)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        _logger.LogDebug("Competitor {CompetitorId} {Found}", id, result is not null ? "found" : "not found");
        return result;
    }

    public async Task<List<Competitor>> ListByTeamAsync(Guid teamId, CancellationToken ct = default)
    {
        _logger.LogDebug("Listing competitors for team {TeamId}", teamId);
        var results = await _db.Set<Competitor>().Where(c => c.TeamId == teamId).ToListAsync(ct);
        _logger.LogDebug("Found {Count} competitors for team {TeamId}", results.Count, teamId);
        return results;
    }

    public async Task AddAsync(Competitor competitor, CancellationToken ct = default)
    {
        _logger.LogInformation("Adding competitor {CompetitorId} for team {TeamId}", competitor.Id, competitor.TeamId);
        await _db.Set<Competitor>().AddAsync(competitor, ct);
        await _db.SaveChangesAsync(ct);
        _logger.LogDebug("Added competitor {CompetitorId}", competitor.Id);
    }

    public async Task UpdateAsync(Competitor competitor, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating competitor {CompetitorId}", competitor.Id);
        _db.Set<Competitor>().Update(competitor);
        await _db.SaveChangesAsync(ct);
        _logger.LogDebug("Updated competitor {CompetitorId}", competitor.Id);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        _logger.LogInformation("Archiving competitor {CompetitorId}", id);
        var competitor = await GetByIdAsync(id, ct);
        if (competitor is not null)
        {
            competitor.TransitionTo(LifecycleState.Archived);
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Archived competitor {CompetitorId}", id);
        }
        else
        {
            _logger.LogWarning("Competitor {CompetitorId} not found for archival", id);
        }
    }
}
