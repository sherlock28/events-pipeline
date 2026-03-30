namespace Ingestion.Worker.Options;

public class BatchProcessingOptions
{
    public const string SectionName = "BatchProcessing";

    public int MaxBufferSizeBeforeInsert { get; set; } = 500;
    public int MaxBufferWaitTimeSeconds { get; set; } = 10;
}
