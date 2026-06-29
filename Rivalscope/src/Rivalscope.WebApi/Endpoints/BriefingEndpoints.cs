using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Features.Briefings;

namespace Rivalscope.WebApi.Endpoints;

public static class BriefingEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/api/v1/competitors/{competitorId}/briefings", async (
            Guid competitorId, GenerateBriefingCommand command, IMediator mediator,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BriefingEndpoints");
            logger.LogInformation("POST /api/v1/competitors/{CompetitorId}/briefings", competitorId);
            var result = await mediator.Send(command);
            logger.LogDebug("POST briefing for {CompetitorId} result: {Success}, BriefingId={BriefingId}",
                competitorId, result.IsSuccess, result.IsSuccess ? result.Value?.BriefingId : null);
            return result.IsSuccess
                ? Results.Accepted($"/api/v1/briefings/{result.Value!.BriefingId}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapGet("/api/v1/briefings/{briefingId}", async (
            Guid briefingId, IMediator mediator, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BriefingEndpoints");
            logger.LogInformation("GET /api/v1/briefings/{BriefingId}", briefingId);
            var result = await mediator.Send(new GetBriefingQuery(briefingId));
            logger.LogDebug("GET briefing {BriefingId} result: {Found}", briefingId, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).RequireAuthorization();

        app.MapGet("/api/v1/competitors/{competitorId}/briefings", async (
            Guid competitorId, IMediator mediator, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BriefingEndpoints");
            logger.LogInformation("GET /api/v1/competitors/{CompetitorId}/briefings", competitorId);
            var result = await mediator.Send(new ListBriefingsQuery(competitorId));
            logger.LogDebug("GET briefings for {CompetitorId} result: {Success} ({Count} items)",
                competitorId, result.IsSuccess, result.IsSuccess ? result.Value?.Count : 0);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();
    }
}
