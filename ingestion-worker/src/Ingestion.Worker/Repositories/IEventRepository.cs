using Ingestion.Worker.Models;

namespace Ingestion.Worker.Repositories;

public interface IEventRepository
{
    Task InsertBatchAsync(List<Event> events);
}
