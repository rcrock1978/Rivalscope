using System.Text.Json;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rivalscope.Infrastructure.Persistence;

namespace Rivalscope.Infrastructure.Messaging;

public class OutboxDispatcher : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxDispatcher> _logger;

    public OutboxDispatcher(IServiceScopeFactory scopeFactory, ILogger<OutboxDispatcher> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox dispatcher started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<RivalscopeDbContext>();
                var publishEndpoint = scope.ServiceProvider
                    .GetRequiredService<IPublishEndpoint>();

                var pending = await db.Set<OutboxMessage>()
                    .Where(m => m.ProcessedOn == null)
                    .OrderBy(m => m.CreatedOn)
                    .Take(50)
                    .ToListAsync(stoppingToken);

                _logger.LogDebug("Outbox cycle: {PendingCount} messages pending", pending.Count);

                var dispatched = 0;
                var failed = 0;
                foreach (var message in pending)
                {
                    _logger.LogTrace("Processing outbox message {MessageId} type {EventType}",
                        message.Id, message.EventType);
                    var eventType = Type.GetType(message.EventType);
                    if (eventType is not null)
                    {
                        try
                        {
                            var deserialized = JsonSerializer.Deserialize(
                                message.Payload, eventType);
                            if (deserialized is not null)
                            {
                                await publishEndpoint.Publish(deserialized, eventType,
                                    stoppingToken);
                                _logger.LogTrace("Published outbox message {MessageId} as {EventType}",
                                    message.Id, eventType.Name);
                                dispatched++;
                            }
                            else
                            {
                                _logger.LogWarning("Failed to deserialize outbox message {MessageId} as {EventType}",
                                    message.Id, eventType.Name);
                                failed++;
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to publish outbox message {MessageId} type {EventType}",
                                message.Id, message.EventType);
                            failed++;
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Unknown event type {EventType} for outbox message {MessageId}",
                            message.EventType, message.Id);
                        failed++;
                    }

                    message.ProcessedOn = DateTime.UtcNow;
                }

                await db.SaveChangesAsync(stoppingToken);
                _logger.LogInformation("Outbox cycle complete: {Dispatched} dispatched, {Failed} failed out of {Total}",
                    dispatched, failed, pending.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox dispatch cycle failed");
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
