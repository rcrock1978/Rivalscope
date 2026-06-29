using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;

namespace Rivalscope.Application.Features.Briefings;

public record ListBriefingsQuery(Guid CompetitorId) : IRequest<Result<List<BriefingDetailResponse>>>;

public class ListBriefingsHandler : IRequestHandler<ListBriefingsQuery, Result<List<BriefingDetailResponse>>>
{
    private readonly IBriefingRepository _repo;
    private readonly ILogger<ListBriefingsHandler> _logger;

    public ListBriefingsHandler(IBriefingRepository repo, ILogger<ListBriefingsHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<List<BriefingDetailResponse>>> Handle(
        ListBriefingsQuery request, CancellationToken ct)
    {
        _logger.LogDebug("Listing briefings for competitor {CompetitorId}", request.CompetitorId);

        var briefings = await _repo.ListByCompetitorAsync(request.CompetitorId, ct);

        _logger.LogTrace("Retrieved {Count} briefings for competitor {CompetitorId}", briefings.Count, request.CompetitorId);

        var result = briefings.Select(b => new BriefingDetailResponse(
            b.Id, b.CompetitorId, b.Title, b.Summary,
            b.Status.ToString(), b.GeneratedAt, b.CreatedOn)).ToList();

        _logger.LogInformation("Listed {Count} briefings for competitor {CompetitorId}", result.Count, request.CompetitorId);
        return Result<List<BriefingDetailResponse>>.Success(result);
    }
}
