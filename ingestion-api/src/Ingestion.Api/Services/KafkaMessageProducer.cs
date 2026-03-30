using Confluent.Kafka;
using System.Text.Json;
using Ingestion.Api.Interfaces;
using Ingestion.Api.Options;
using Microsoft.Extensions.Options;

namespace Ingestion.Api.Services;

public class KafkaMessageProducer : IMessageProducer
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaMessageProducer> _logger;
    private readonly string _topic = "events";

    public KafkaMessageProducer(IOptions<MessagingOptions> messagingOptions, ILogger<KafkaMessageProducer> logger)
    {
        _logger = logger;
        var options = messagingOptions.Value;

        _logger.LogInformation("Initializing Kafka producer with bootstrap servers: {BootstrapServers}", options.BootstrapServers);

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = options.BootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true,
            MessageSendMaxRetries = options.Retries,
            MaxInFlight = 1,
            RequestTimeoutMs = options.RequestTimeoutMs,
            CompressionType = CompressionType.Lz4
        };

        _producer = new ProducerBuilder<string, string>(producerConfig).Build();
        _logger.LogInformation("Kafka producer initialized successfully");
    }

    public async Task ProduceAsync<T>(T message, string key)
    {
        try
        {
            var json = JsonSerializer.Serialize(message);
            _logger.LogDebug("Producing message to {Topic} with key {Key}: {Message}", _topic, key, json);

            var result = await _producer.ProduceAsync(_topic, new Message<string, string>
            {
                Key = key,
                Value = json
            });

            _logger.LogInformation("Message produced successfully. Topic: {Topic}, Partition: {Partition}, Offset: {Offset}",
                result.Topic, result.Partition, result.Offset);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error producing message to {Topic} with key {Key}", _topic, key);
            throw;
        }
    }
}
