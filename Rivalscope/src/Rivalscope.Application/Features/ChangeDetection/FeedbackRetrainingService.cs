namespace Rivalscope.Application.Features.ChangeDetection;

public class FeedbackRetrainingService
{
    private readonly SourceMonitorService _monitor;

    public FeedbackRetrainingService(SourceMonitorService monitor) => _monitor = monitor;

    public double AdjustScore(double originalScore, string feedback, int totalFeedbackCount)
    {
        if (totalFeedbackCount < 10) return originalScore;

        var adjustment = feedback switch
        {
            "Relevant" => 0.05,
            "Irrelevant" => -0.1,
            _ => 0
        };

        return Math.Clamp(originalScore + adjustment, 0.0, 1.0);
    }
}
