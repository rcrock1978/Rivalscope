using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Features.ChangeDetection;
using Rivalscope.Application.Features.PricingHistory;

namespace Rivalscope.WebApi.Endpoints;

public static class ChangeEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/api/v1/competitors/{competitorId}/changes", async (
            Guid competitorId, DateTime? from, DateTime? to, double? minScore,
            IMediator mediator, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("ChangeEndpoints");
            logger.LogInformation("GET /api/v1/competitors/{CompetitorId}/changes (from={From}, to={To}, minScore={MinScore})",
                competitorId, from, to, minScore);
            var result = await mediator.Send(new GetRecentChangesQuery(
                competitorId, from, to, minScore));
            logger.LogDebug("GET changes for {CompetitorId} result: {Success} ({Count} items)",
                competitorId, result.IsSuccess, result.IsSuccess ? result.Value?.Count : 0);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapPost("/api/v1/changes/{changeId}/feedback", async (
            Guid changeId, SubmitChangeFeedbackCommand command, IMediator mediator,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("ChangeEndpoints");
            logger.LogInformation("POST /api/v1/changes/{ChangeId}/feedback", changeId);
            var result = await mediator.Send(command with { ChangeEventId = changeId });
            logger.LogDebug("POST feedback for {ChangeId} result: {Success}", changeId, result.IsSuccess);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();
    }
}
