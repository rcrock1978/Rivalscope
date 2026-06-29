using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Infrastructure.Persistence;

public class BriefingRepository : IBriefingRepository
{
    private readonly RivalscopeDbContext _db;
    private readonly ILogger<BriefingRepository> _logger;

    public BriefingRepository(RivalscopeDbContext db, ILogger<BriefingRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Briefing?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _logger.LogDebug("Getting briefing by ID: {BriefingId}", id);
        var result = await _db.Set<Briefing>().FirstOrDefaultAsync(b => b.Id == id, ct);
        _logger.LogDebug("Briefing {BriefingId} {Found}", id, result is not null ? "found" : "not found");
        return result;
    }

    public async Task<List<Briefing>> ListByCompetitorAsync(Guid competitorId, CancellationToken ct = default)
    {
        _logger.LogDebug("Listing briefings for competitor {CompetitorId}", competitorId);
        var results = await _db.Set<Briefing>()
            .Where(b => b.CompetitorId == competitorId)
            .OrderByDescending(b => b.CreatedOn)
            .ToListAsync(ct);
        _logger.LogDebug("Found {Count} briefings for competitor {CompetitorId}", results.Count, competitorId);
        return results;
    }

    public async Task AddAsync(Briefing briefing, CancellationToken ct = default)
    {
        _logger.LogInformation("Adding briefing {BriefingId} for competitor {CompetitorId}",
            briefing.Id, briefing.CompetitorId);
        await _db.Set<Briefing>().AddAsync(briefing, ct);
        await _db.SaveChangesAsync(ct);
        _logger.LogDebug("Added briefing {BriefingId}", briefing.Id);
    }
}
