using Ingestion.Worker.Models;
using Npgsql;

namespace Ingestion.Worker.Repositories;

public class EventRepository(IConfiguration config, ILogger<EventRepository> logger) : IEventRepository
{
    private readonly IConfiguration _config = config;
    private readonly ILogger<EventRepository> _logger = logger;

    public async Task InsertBatchAsync(List<Event> events)
    {
        try
        {
            var connectionString = _config.GetConnectionString("EventsDb");
            _logger.LogDebug("Connecting to database for batch insert");
            
            await using var conn = new NpgsqlConnection(connectionString);
            await conn.OpenAsync();
            _logger.LogDebug("Database connection opened successfully");

            using var writer = conn.BeginBinaryImport(
                "COPY events (id, event_type, source, actor_id, target_id, severity, payload, tags, status, correlation_id, created_at) FROM STDIN (FORMAT BINARY)");

            foreach (var ev in events)
            {
                writer.StartRow();
                writer.Write(ev.Id, NpgsqlTypes.NpgsqlDbType.Uuid);
                writer.Write(ev.EventType, NpgsqlTypes.NpgsqlDbType.Text);
                writer.Write(ev.Source, NpgsqlTypes.NpgsqlDbType.Text);
                writer.Write(ev.ActorId, NpgsqlTypes.NpgsqlDbType.Uuid);
                writer.Write(ev.TargetId, NpgsqlTypes.NpgsqlDbType.Uuid);
                writer.Write(ev.Severity, NpgsqlTypes.NpgsqlDbType.Text);
                writer.Write(ev.Payload, NpgsqlTypes.NpgsqlDbType.Jsonb);
                writer.Write(ev.Tags?.ToArray(), NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Text);
                writer.Write(ev.Status, NpgsqlTypes.NpgsqlDbType.Text);
                writer.Write(ev.CorrelationId, NpgsqlTypes.NpgsqlDbType.Uuid);
                writer.Write(ev.CreatedAt, NpgsqlTypes.NpgsqlDbType.TimestampTz);
            }

            await writer.CompleteAsync();
            _logger.LogInformation("Successfully inserted {EventCount} events into database", events.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inserting batch of {EventCount} events into database", events.Count);
            throw;
        }
    }
}
