using System.Security.Claims;
using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Features.PricingHistory;

namespace Rivalscope.WebApi.Endpoints;

public static class AlertEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/api/v1/alerts/configs", async (HttpContext http, IMediator mediator, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("AlertEndpoints");
            var teamId = GetTeamId(http);
            var userId = GetUserId(http);
            logger.LogInformation("GET /api/v1/alerts/configs [User={UserId}, TeamId={TeamId}]", userId, teamId);
            var result = await mediator.Send(new ListAlertConfigsQuery(teamId, userId));
            logger.LogDebug("GET alert configs result: {Success} ({Count} items)",
                result.IsSuccess, result.IsSuccess ? result.Value?.Count : 0);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapPut("/api/v1/alerts/configs/{competitorId}", async (
            Guid competitorId, SetAlertConfigCommand command, IMediator mediator,
            HttpContext http, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("AlertEndpoints");
            var userId = GetUserId(http);
            logger.LogInformation("PUT /api/v1/alerts/configs/{CompetitorId} [User={UserId}]", competitorId, userId);
            var result = await mediator.Send(command with
            {
                CompetitorId = competitorId,
                UserId = userId
            });
            logger.LogDebug("PUT alert config for {CompetitorId} result: {Success}", competitorId, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapDelete("/api/v1/alerts/configs/{competitorId}", async (
            Guid competitorId, IMediator mediator, HttpContext http, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("AlertEndpoints");
            var userId = GetUserId(http);
            logger.LogInformation("DELETE /api/v1/alerts/configs/{CompetitorId} [User={UserId}]", competitorId, userId);
            var result = await mediator.Send(new DeleteAlertConfigCommand(competitorId, userId));
            logger.LogDebug("DELETE alert config for {CompetitorId} result: {Success}", competitorId, result.IsSuccess);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapGet("/api/v1/competitors/{competitorId}/pricing-history", async (
            Guid competitorId, DateTime? from, DateTime? to, IMediator mediator,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("AlertEndpoints");
            logger.LogInformation("GET /api/v1/competitors/{CompetitorId}/pricing-history (from={From}, to={To})",
                competitorId, from, to);
            var result = await mediator.Send(new GetPricingHistoryQuery(competitorId, from, to));
            logger.LogDebug("GET pricing history for {CompetitorId} result: {Success}", competitorId, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapGet("/api/v1/competitors/{competitorId}/feature-history", async (
            Guid competitorId, DateTime? from, DateTime? to, IMediator mediator,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("AlertEndpoints");
            logger.LogInformation("GET /api/v1/competitors/{CompetitorId}/feature-history (from={From}, to={To})",
                competitorId, from, to);
            var result = await mediator.Send(new GetFeatureDiffHistoryQuery(competitorId, from, to));
            logger.LogDebug("GET feature history for {CompetitorId} result: {Success}", competitorId, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();
    }

    private static Guid GetTeamId(HttpContext http)
    {
        var teamIdClaim = http.User.FindFirst("team_id")?.Value;
        return Guid.TryParse(teamIdClaim, out var id) ? id : Guid.Empty;
    }

    private static Guid GetUserId(HttpContext http)
    {
        var sub = http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                  ?? http.User.FindFirst("sub")?.Value;
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}
