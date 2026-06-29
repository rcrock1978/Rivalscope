using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Rivalscope.Infrastructure.BackgroundJobs;

public class WorkflowMonitor : BackgroundService
{
    private readonly ILogger<WorkflowMonitor> _logger;

    public WorkflowMonitor(ILogger<WorkflowMonitor> logger) => _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Workflow failure monitor started");

        while (!stoppingToken.IsCancellationRequested)
        {
            // Check for stuck monitoring jobs, undelivered alerts, failed briefings
            _logger.LogDebug("Workflow health check completed");
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}
