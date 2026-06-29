using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Ports;

public interface ICompetitorRepository
{
    Task<Competitor?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Competitor>> ListByTeamAsync(Guid teamId, CancellationToken ct = default);
    Task AddAsync(Competitor competitor, CancellationToken ct = default);
    Task UpdateAsync(Competitor competitor, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IChangeEventRepository
{
    Task<ChangeEvent?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<ChangeEvent>> ListByCompetitorAsync(Guid competitorId,
        DateTime? from = null, DateTime? to = null, double? minScore = null,
        CancellationToken ct = default);
    Task AddAsync(ChangeEvent changeEvent, CancellationToken ct = default);
    Task UpdateAsync(ChangeEvent changeEvent, CancellationToken ct = default);
}

public interface IBriefingRepository
{
    Task<Briefing?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Briefing>> ListByCompetitorAsync(Guid competitorId, CancellationToken ct = default);
    Task AddAsync(Briefing briefing, CancellationToken ct = default);
}

public interface IBattlecardRepository
{
    Task<Battlecard?> GetByCompetitorAsync(Guid competitorId, CancellationToken ct = default);
    Task AddAsync(Battlecard battlecard, CancellationToken ct = default);
    Task UpdateAsync(Battlecard battlecard, CancellationToken ct = default);
}

public interface IAlertConfigRepository
{
    Task<List<AlertConfig>> ListByTeamAsync(Guid teamId, CancellationToken ct = default);
    Task<AlertConfig?> GetByUserAndCompetitorAsync(Guid userId, Guid competitorId, CancellationToken ct = default);
    Task AddAsync(AlertConfig config, CancellationToken ct = default);
    Task UpdateAsync(AlertConfig config, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
