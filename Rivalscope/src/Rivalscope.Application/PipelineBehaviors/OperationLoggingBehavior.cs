using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Rivalscope.Application.PipelineBehaviors;

public class OperationLoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<OperationLoggingBehavior<TRequest, TResponse>> _logger;

    public OperationLoggingBehavior(ILogger<OperationLoggingBehavior<TRequest, TResponse>> logger)
        => _logger = logger;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var requestName = typeof(TRequest).Name;
        var correlationId = Activity.Current?.Id ?? Guid.NewGuid().ToString("N");
        var opType = InferOperationType(requestName);
        var entityType = InferEntityType(requestName);

        using var _ = _logger.BeginScope(new Dictionary<string, object>
        {
            ["OperationType"] = opType,
            ["EntityType"] = entityType,
            ["CorrelationId"] = correlationId,
            ["RequestName"] = requestName
        });

        var sw = Stopwatch.StartNew();
        _logger.LogInformation("Handling {RequestName} — {OperationType} {EntityType}",
            requestName, opType, entityType);

        try
        {
            var response = await next();
            sw.Stop();
            _logger.LogInformation("Handled {RequestName} in {ElapsedMs}ms — {OperationType} {EntityType}",
                requestName, sw.ElapsedMilliseconds, opType, entityType);
            return response;
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Failed {RequestName} after {ElapsedMs}ms — {OperationType} {EntityType}",
                requestName, sw.ElapsedMilliseconds, opType, entityType);
            throw;
        }
    }

    private static string InferOperationType(string requestName)
    {
        if (requestName.StartsWith("Get") || requestName.StartsWith("List") || requestName.StartsWith("Find"))
            return "Read";
        if (requestName.StartsWith("Create") || requestName.StartsWith("Register") || requestName.StartsWith("Add") || requestName.StartsWith("Generate"))
            return "Create";
        if (requestName.StartsWith("Update") || requestName.StartsWith("Set") || requestName.StartsWith("Modify") || requestName.StartsWith("Submit") || requestName.StartsWith("Score") || requestName.StartsWith("Pause") || requestName.StartsWith("Resume"))
            return "Update";
        if (requestName.StartsWith("Delete") || requestName.StartsWith("Remove") || requestName.StartsWith("Revert"))
            return "Delete";
        return "Unknown";
    }

    private static string InferEntityType(string requestName)
    {
        foreach (var entity in new[] { "Competitor", "Source", "Change", "Briefing", "Battlecard", "Alert", "Pricing" })
        {
            if (requestName.Contains(entity, StringComparison.OrdinalIgnoreCase))
                return entity;
        }
        return "Unknown";
    }
}
