using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.Briefings;

public record GetBriefingQuery(Guid Id) : IRequest<Result<BriefingDetailResponse>>;

public record BriefingDetailResponse(
    Guid Id, Guid CompetitorId, string Title, string? Summary,
    string Status, DateTime? GeneratedAt, DateTime CreatedOn);

public class GetBriefingHandler : IRequestHandler<GetBriefingQuery, Result<BriefingDetailResponse>>
{
    private readonly IBriefingRepository _repo;
    private readonly ILogger<GetBriefingHandler> _logger;

    public GetBriefingHandler(IBriefingRepository repo, ILogger<GetBriefingHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<BriefingDetailResponse>> Handle(
        GetBriefingQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Fetching briefing {BriefingId}", request.Id);

        var briefing = await _repo.GetByIdAsync(request.Id, ct);
        if (briefing is null)
        {
            _logger.LogWarning("Briefing {BriefingId} not found", request.Id);
            return Result<BriefingDetailResponse>.Failure("Briefing not found");
        }

        _logger.LogInformation("Returning briefing {BriefingId} for competitor {CompetitorId}", briefing.Id, briefing.CompetitorId);
        return Result<BriefingDetailResponse>.Success(new BriefingDetailResponse(
            briefing.Id, briefing.CompetitorId, briefing.Title, briefing.Summary,
            briefing.Status.ToString(), briefing.GeneratedAt, briefing.CreatedOn));
    }
}
