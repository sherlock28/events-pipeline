namespace Ingestion.Worker.Models;

public class Event
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = null!;
    public string? Source { get; set; }
    public Guid? ActorId { get; set; }
    public Guid? TargetId { get; set; }
    public string? Severity { get; set; }
    public string? Payload { get; set; }
    public List<string>? Tags { get; set; }
    public string? Status { get; set; }
    public Guid? CorrelationId { get; set; }
    public DateTime CreatedAt { get; set; }
}