using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Infrastructure.Persistence;

public class ChangeEventRepository : IChangeEventRepository
{
    private readonly RivalscopeDbContext _db;
    private readonly ILogger<ChangeEventRepository> _logger;

    public ChangeEventRepository(RivalscopeDbContext db, ILogger<ChangeEventRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<ChangeEvent?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _logger.LogDebug("Getting change event by ID: {ChangeEventId}", id);
        var result = await _db.Set<ChangeEvent>().FirstOrDefaultAsync(e => e.Id == id, ct);
        _logger.LogDebug("Change event {ChangeEventId} {Found}", id, result is not null ? "found" : "not found");
        return result;
    }

    public async Task<List<ChangeEvent>> ListByCompetitorAsync(Guid competitorId,
        DateTime? from = null, DateTime? to = null, double? minScore = null,
        CancellationToken ct = default)
    {
        _logger.LogDebug("Listing change events for competitor {CompetitorId} (from: {From}, to: {To}, minScore: {MinScore})",
            competitorId, from, to, minScore);
        var query = _db.Set<ChangeEvent>().Where(e => e.CompetitorId == competitorId);
        if (from.HasValue) query = query.Where(e => e.DetectedAt >= from.Value);
        if (to.HasValue) query = query.Where(e => e.DetectedAt <= to.Value);
        if (minScore.HasValue) query = query.Where(e => e.SignificanceScore >= minScore.Value);
        var results = await query.OrderByDescending(e => e.DetectedAt).ToListAsync(ct);
        _logger.LogDebug("Found {Count} change events for competitor {CompetitorId}", results.Count, competitorId);
        return results;
    }

    public async Task AddAsync(ChangeEvent changeEvent, CancellationToken ct = default)
    {
        _logger.LogInformation("Adding change event {ChangeEventId} for competitor {CompetitorId}",
            changeEvent.Id, changeEvent.CompetitorId);
        await _db.Set<ChangeEvent>().AddAsync(changeEvent, ct);
        await _db.SaveChangesAsync(ct);
        _logger.LogDebug("Added change event {ChangeEventId}", changeEvent.Id);
    }

    public async Task UpdateAsync(ChangeEvent changeEvent, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating change event {ChangeEventId}", changeEvent.Id);
        _db.Set<ChangeEvent>().Update(changeEvent);
        await _db.SaveChangesAsync(ct);
        _logger.LogDebug("Updated change event {ChangeEventId}", changeEvent.Id);
    }
}
