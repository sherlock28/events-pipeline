namespace Ingestion.Api.Interfaces;

public interface IMessageProducer
{
    Task ProduceAsync<T>(T message, string key);
}
