using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Infrastructure.Persistence;

public class BattlecardRepository : IBattlecardRepository
{
    private readonly RivalscopeDbContext _db;
    private readonly ILogger<BattlecardRepository> _logger;

    public BattlecardRepository(RivalscopeDbContext db, ILogger<BattlecardRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Battlecard?> GetByCompetitorAsync(Guid competitorId, CancellationToken ct = default)
    {
        _logger.LogDebug("Getting battlecard for competitor {CompetitorId}", competitorId);
        var result = await _db.Set<Battlecard>()
            .FirstOrDefaultAsync(b => b.CompetitorId == competitorId, ct);
        _logger.LogDebug("Battlecard for competitor {CompetitorId} {Found}",
            competitorId, result is not null ? "found" : "not found");
        return result;
    }

    public async Task AddAsync(Battlecard battlecard, CancellationToken ct = default)
    {
        _logger.LogInformation("Adding battlecard for competitor {CompetitorId}", battlecard.CompetitorId);
        await _db.Set<Battlecard>().AddAsync(battlecard, ct);
        await _db.SaveChangesAsync(ct);
        _logger.LogDebug("Added battlecard for competitor {CompetitorId}", battlecard.CompetitorId);
    }

    public async Task UpdateAsync(Battlecard battlecard, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating battlecard for competitor {CompetitorId}", battlecard.CompetitorId);
        _db.Set<Battlecard>().Update(battlecard);
        await _db.SaveChangesAsync(ct);
        _logger.LogDebug("Updated battlecard for competitor {CompetitorId}", battlecard.CompetitorId);
    }
}
