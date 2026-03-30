namespace Ingestion.Worker.Options;

public class MessagingOptions
{
    public const string SectionName = "MessagingBroker";

    public string BootstrapServers { get; set; } = "localhost:9092";
    public string GroupId { get; set; } = "events-consumer";
    public int SessionTimeoutMs { get; set; } = 10000;
}
