using System.Security.Claims;
using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Features.SourceRegistry;
using Rivalscope.Application.Services;
using Rivalscope.Domain.Entities;

namespace Rivalscope.WebApi.Endpoints;

public static class CompetitorEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/api/v1/competitors", async (IMediator mediator, HttpContext http, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("CompetitorEndpoints");
            var teamId = GetTeamId(http);
            logger.LogInformation("GET /api/v1/competitors [TeamId={TeamId}]", teamId);
            var result = await mediator.Send(new ListCompetitorsQuery(teamId));
            logger.LogDebug("GET /api/v1/competitors result: {Success} ({Count} items)",
                result.IsSuccess, result.IsSuccess ? result.Value?.Count : 0);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapGet("/api/v1/competitors/{id}", async (Guid id, IMediator mediator, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("CompetitorEndpoints");
            logger.LogInformation("GET /api/v1/competitors/{CompetitorId}", id);
            var result = await mediator.Send(new GetCompetitorQuery(id));
            logger.LogDebug("GET /api/v1/competitors/{CompetitorId} result: {Found}", id, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).RequireAuthorization();

        app.MapPost("/api/v1/competitors", async (
            RegisterCompetitorCommand command,
            IMediator mediator,
            RoleService roles,
            HttpContext http,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("CompetitorEndpoints");
            var userId = http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? http.User.FindFirst("sub")?.Value;
            if (userId is null) return Results.Unauthorized();

            var roleClaim = http.User.FindFirst(ClaimTypes.Role)?.Value
                ?? http.User.FindFirst("role")?.Value ?? "Viewer";

            if (!Enum.TryParse<UserRole>(roleClaim, true, out var userRole))
                return Results.Json(new { error = "Invalid role claim" }, statusCode: 403);

            if (!roles.CanMutate(userRole))
                return Results.Json(new { error = "Forbidden" }, statusCode: 403);

            var teamId = GetTeamId(http);
            logger.LogInformation("POST /api/v1/competitors [User={UserId}, TeamId={TeamId}]", userId, teamId);
            var result = await mediator.Send(command with { TeamId = teamId });
            logger.LogDebug("POST /api/v1/competitors result: {Success}, Id={CompetitorId}",
                result.IsSuccess, result.IsSuccess ? result.Value?.Id : null);
            return result.IsSuccess
                ? Results.Created($"/api/v1/competitors/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapPut("/api/v1/competitors/{id}", async (
            Guid id, UpdateCompetitorCommand command, IMediator mediator,
            RoleService roles, HttpContext http, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("CompetitorEndpoints");
            if (!await CanMutate(roles, http)) return Results.Json(new { error = "Forbidden" }, statusCode: 403);

            var teamId = GetTeamId(http);
            logger.LogInformation("PUT /api/v1/competitors/{CompetitorId} [TeamId={TeamId}]", id, teamId);
            var result = await mediator.Send(command with { Id = id, TeamId = teamId });
            logger.LogDebug("PUT /api/v1/competitors/{CompetitorId} result: {Success}", id, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapDelete("/api/v1/competitors/{id}", async (
            Guid id, IMediator mediator, RoleService roles, HttpContext http, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("CompetitorEndpoints");
            if (!await CanMutate(roles, http)) return Results.Json(new { error = "Forbidden" }, statusCode: 403);

            logger.LogInformation("DELETE /api/v1/competitors/{CompetitorId}", id);
            var result = await mediator.Send(new RemoveCompetitorCommand(id));
            logger.LogDebug("DELETE /api/v1/competitors/{CompetitorId} result: {Success}", id, result.IsSuccess);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapPut("/api/v1/competitors/{competitorId}/sources/{sourceId}", async (
            Guid competitorId, Guid sourceId, UpdateSourceCommand command,
            IMediator mediator, RoleService roles, HttpContext http, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("CompetitorEndpoints");
            if (!await CanMutate(roles, http)) return Results.Json(new { error = "Forbidden" }, statusCode: 403);

            logger.LogInformation("PUT /api/v1/competitors/{CompetitorId}/sources/{SourceId}", competitorId, sourceId);
            var result = await mediator.Send(command with { CompetitorId = competitorId, SourceId = sourceId });
            logger.LogDebug("PUT /api/v1/competitors/{CompetitorId}/sources/{SourceId} result: {Success}",
                competitorId, sourceId, result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapPost("/api/v1/competitors/{competitorId}/sources/{sourceId}/pause", async (
            Guid competitorId, Guid sourceId, IMediator mediator,
            RoleService roles, HttpContext http, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("CompetitorEndpoints");
            if (!await CanMutate(roles, http)) return Results.Json(new { error = "Forbidden" }, statusCode: 403);

            logger.LogInformation("POST /api/v1/competitors/{CompetitorId}/sources/{SourceId}/pause", competitorId, sourceId);
            var result = await mediator.Send(new PauseSourceCommand(competitorId, sourceId));
            logger.LogDebug("POST pause source result: {Success}", result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapPost("/api/v1/competitors/{competitorId}/sources/{sourceId}/resume", async (
            Guid competitorId, Guid sourceId, IMediator mediator,
            RoleService roles, HttpContext http, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("CompetitorEndpoints");
            if (!await CanMutate(roles, http)) return Results.Json(new { error = "Forbidden" }, statusCode: 403);

            logger.LogInformation("POST /api/v1/competitors/{CompetitorId}/sources/{SourceId}/resume", competitorId, sourceId);
            var result = await mediator.Send(new ResumeSourceCommand(competitorId, sourceId));
            logger.LogDebug("POST resume source result: {Success}", result.IsSuccess);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        app.MapDelete("/api/v1/competitors/{competitorId}/sources/{sourceId}", async (
            Guid competitorId, Guid sourceId, IMediator mediator,
            RoleService roles, HttpContext http, ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("CompetitorEndpoints");
            if (!await CanMutate(roles, http)) return Results.Json(new { error = "Forbidden" }, statusCode: 403);

            logger.LogInformation("DELETE /api/v1/competitors/{CompetitorId}/sources/{SourceId}", competitorId, sourceId);
            var result = await mediator.Send(new RemoveSourceCommand(competitorId, sourceId));
            logger.LogDebug("DELETE source result: {Success}", result.IsSuccess);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();
    }

    private static Guid GetTeamId(HttpContext http)
    {
        var teamIdClaim = http.User.FindFirst("team_id")?.Value;
        return Guid.TryParse(teamIdClaim, out var id) ? id : Guid.Empty;
    }

    private static async Task<bool> CanMutate(RoleService roles, HttpContext http)
    {
        var roleClaim = http.User.FindFirst(ClaimTypes.Role)?.Value
            ?? http.User.FindFirst("role")?.Value ?? "Viewer";
        return Enum.TryParse<UserRole>(roleClaim, true, out var userRole)
            && roles.CanMutate(userRole);
    }
}
