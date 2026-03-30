using System.Text.Json;
using Confluent.Kafka;
using Ingestion.Worker.Models;
using Ingestion.Worker.Options;
using Ingestion.Worker.Repositories;
using Microsoft.Extensions.Options;


namespace Ingestion.Worker.Workers;

public class EventIngestionWorker(
        ILogger<EventIngestionWorker> logger,
        IOptions<BatchProcessingOptions> batchOptions,
        IOptions<MessagingOptions> messagingOptions,
        IEventRepository eventRepository) : BackgroundService
{
    private readonly ILogger<EventIngestionWorker> _logger = logger;
    private readonly BatchProcessingOptions _batchOptions = batchOptions.Value;
    private readonly MessagingOptions _messagingOptions = messagingOptions.Value;
    private readonly IEventRepository _eventRepository = eventRepository;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting Kafka consumer with bootstrap servers: {BootstrapServers}", _messagingOptions.BootstrapServers);

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _messagingOptions.BootstrapServers,
            GroupId = _messagingOptions.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            SessionTimeoutMs = _messagingOptions.SessionTimeoutMs
        };

        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe("events");

        _logger.LogInformation("Consumer subscribed to topic: events");

        var buffer = new List<Event>(_batchOptions.MaxBufferSizeBeforeInsert);
        int processedCount = 0;
        var lastFlush = DateTime.UtcNow;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var cr = consumer.Consume(stoppingToken);
                if (cr?.Message == null) continue;

                var ev = JsonSerializer.Deserialize<Event>(cr.Message.Value);
                if (ev != null) 
                {
                    buffer.Add(ev);
                    _logger.LogDebug("Event buffered: {EventId}, Type: {EventType}. Buffer size: {BufferSize}", 
                        ev.Id, ev.EventType, buffer.Count);
                }

                var timeElapsed = DateTime.UtcNow - lastFlush;

                if (buffer.Count >= _batchOptions.MaxBufferSizeBeforeInsert ||
                    timeElapsed.TotalSeconds >= _batchOptions.MaxBufferWaitTimeSeconds)
                {
                     _logger.LogInformation("Flushing buffer: {BufferCount} events (elapsed {ElapsedSeconds}s)",
                            buffer.Count, timeElapsed.TotalSeconds);

                    await _eventRepository.InsertBatchAsync(buffer);

                    processedCount += buffer.Count;
                    consumer.Commit();
                    buffer.Clear();
                    lastFlush = DateTime.UtcNow;

                    _logger.LogInformation("Batch committed successfully. Total processed: {TotalProcessed}", processedCount);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Kafka consumer stopping due to cancellation.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error consuming events");
            }
        }

        _logger.LogInformation("Worker stopped. Total events processed: {TotalProcessed}", processedCount);
    }
}
