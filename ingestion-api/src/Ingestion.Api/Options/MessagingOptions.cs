namespace Ingestion.Api.Options;

public class MessagingOptions
{
    public const string SectionName = "MessagingBroker";

    public string BootstrapServers { get; set; } = "localhost:9092";
    public int Retries { get; set; } = int.MaxValue;
    public int RequestTimeoutMs { get; set; } = 30000;
}
