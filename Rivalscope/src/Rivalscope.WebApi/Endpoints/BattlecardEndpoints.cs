using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Features.Battlecards;

namespace Rivalscope.WebApi.Endpoints;

public static class BattlecardEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/api/v1/competitors/{competitorId}/battlecard", async (
            Guid competitorId, IMediator mediator, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BattlecardEndpoints");
            logger.LogInformation("GET /api/v1/competitors/{CompetitorId}/battlecard", competitorId);
            var result = await mediator.Send(new GetBattlecardQuery(competitorId));
            logger.LogDebug("GET battlecard for {CompetitorId} result: {Found}", competitorId, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).RequireAuthorization();

        app.MapPost("/api/v1/competitors/{competitorId}/battlecard", async (
            Guid competitorId, UpdateBattlecardCommand command, IMediator mediator,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BattlecardEndpoints");
            logger.LogInformation("POST /api/v1/competitors/{CompetitorId}/battlecard", competitorId);
            var result = await mediator.Send(command);
            logger.LogDebug("POST battlecard for {CompetitorId} result: {Success}", competitorId, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapPost("/api/v1/competitors/{competitorId}/battlecard/revert", async (
            Guid competitorId, RevertBattlecardCommand command, IMediator mediator,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BattlecardEndpoints");
            logger.LogInformation("POST /api/v1/competitors/{CompetitorId}/battlecard/revert", competitorId);
            var result = await mediator.Send(command);
            logger.LogDebug("POST revert battlecard for {CompetitorId} result: {Success}", competitorId, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapGet("/api/v1/competitors/{competitorId}/battlecard/versions", async (
            Guid competitorId, IMediator mediator, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BattlecardEndpoints");
            logger.LogInformation("GET /api/v1/competitors/{CompetitorId}/battlecard/versions", competitorId);
            var result = await mediator.Send(new ListBattlecardVersionsQuery(competitorId));
            logger.LogDebug("GET battlecard versions for {CompetitorId} result: {Found}", competitorId, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).RequireAuthorization();
    }
}
