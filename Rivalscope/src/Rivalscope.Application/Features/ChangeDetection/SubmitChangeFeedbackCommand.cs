using MediatR;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Application.Features.ChangeDetection;

public record SubmitChangeFeedbackCommand(
    Guid ChangeEventId, string Feedback
) : IRequest<Result<Unit>>;

public class SubmitChangeFeedbackHandler
    : IRequestHandler<SubmitChangeFeedbackCommand, Result<Unit>>
{
    private readonly IChangeEventRepository _repo;
    private readonly ILogger<SubmitChangeFeedbackHandler> _logger;

    public SubmitChangeFeedbackHandler(IChangeEventRepository repo, ILogger<SubmitChangeFeedbackHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<Unit>> Handle(SubmitChangeFeedbackCommand request,
        CancellationToken ct)
    {
        _logger.LogDebug("Submitting feedback for change event {EventId}: {Feedback}", request.ChangeEventId, request.Feedback);

        _logger.LogTrace("Parsing feedback value: {Feedback}", request.Feedback);
        if (!Enum.TryParse<FeedbackState>(request.Feedback, true, out var feedback))
        {
            _logger.LogWarning("Invalid feedback value: {Feedback}", request.Feedback);
            return Result<Unit>.Failure($"Invalid feedback: {request.Feedback}");
        }

        var changeEvent = await _repo.GetByIdAsync(request.ChangeEventId, ct);
        if (changeEvent is null)
        {
            _logger.LogWarning("Change event {EventId} not found for feedback submission", request.ChangeEventId);
            return Result<Unit>.Failure("Change event not found");
        }

        changeEvent.SetFeedback(feedback);
        await _repo.UpdateAsync(changeEvent, ct);

        _logger.LogInformation("Feedback {Feedback} recorded for change event {EventId}", feedback, request.ChangeEventId);
        return Result<Unit>.Success(Unit.Value);
    }
}
