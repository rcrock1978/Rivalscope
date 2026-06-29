using System.Diagnostics;
using System.Net.Http;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Features.ChangeDetection;
using Rivalscope.Domain.Entities;
using Rivalscope.Infrastructure.Persistence;

namespace Rivalscope.Infrastructure.BackgroundJobs;

public class MonitoringWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MonitoringWorker> _logger;

    public MonitoringWorker(IServiceScopeFactory scopeFactory, ILogger<MonitoringWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Monitoring worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<RivalscopeDbContext>();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var monitor = scope.ServiceProvider.GetRequiredService<SourceMonitorService>();
                var httpFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();

                var activeSources = await db.Set<Source>()
                    .Where(s => s.LifecycleState == LifecycleState.Active
                        && (s.LastCheckedAt == null || s.LastCheckedAt < DateTime.UtcNow.AddHours(-1)))
                    .ToListAsync(stoppingToken);

                foreach (var source in activeSources)
                {
                    _logger.LogDebug("Fetching source {SourceId} URL: {Url}", source.Id, source.Url);
                    try
                    {
                        var client = httpFactory.CreateClient();
                        client.Timeout = TimeSpan.FromSeconds(30);
                        var sw = Stopwatch.StartNew();
                        var response = await client.GetAsync(source.Url, stoppingToken);
                        response.EnsureSuccessStatusCode();
                        var fetchedContent = await response.Content.ReadAsStringAsync(stoppingToken);
                        sw.Stop();

                        _logger.LogDebug("Fetched source {SourceId} in {ElapsedMs}ms, content length: {Length}",
                            source.Id, sw.ElapsedMilliseconds, fetchedContent.Length);

                        var currentHash = monitor.HashContent(fetchedContent);
                        _logger.LogTrace("Source {SourceId}: hash {OldHash} -> {NewHash}",
                            source.Id, source.LastContentHash, currentHash);

                        if (source.LastContentHash != null && source.LastContentHash != currentHash)
                        {
                            _logger.LogInformation("Change detected on source {SourceId}, computing diff", source.Id);
                            var diffSummary = monitor.ComputeDiff(source.LastContentText, fetchedContent);
                            if (diffSummary is not null)
                            {
                                _logger.LogInformation("Diff computed for source {SourceId}: {DiffSummary}",
                                    source.Id, diffSummary);
                                await mediator.Send(new ScoreChangeCommand(
                                    source.Id, source.CompetitorId, source.TeamId,
                                    source.LastContentText, fetchedContent, diffSummary), stoppingToken);
                            }
                            else
                            {
                                _logger.LogDebug("Diff was null for source {SourceId} despite hash change", source.Id);
                            }
                        }
                        else
                        {
                            _logger.LogTrace("No change on source {SourceId} (hash unchanged)", source.Id);
                        }

                        source.SetContent(fetchedContent, currentHash);
                        source.SetHealth(HealthStatus.Healthy);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to fetch source {Url}", source.Url);
                        source.SetHealth(HealthStatus.Degraded);
                    }
                }

                await db.SaveChangesAsync(stoppingToken);
                _logger.LogInformation("Monitoring cycle complete: {Count} sources checked, next cycle in 15min", activeSources.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Monitoring cycle failed");
            }

            await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
        }
    }
}
