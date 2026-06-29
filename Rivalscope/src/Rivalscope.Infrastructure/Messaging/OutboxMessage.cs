namespace Rivalscope.Infrastructure.Messaging;

public class OutboxMessage
{
    public Guid Id { get; set; }
    public string AggregateType { get; set; } = string.Empty;
    public Guid AggregateId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public DateTime? ProcessedOn { get; set; }
}
