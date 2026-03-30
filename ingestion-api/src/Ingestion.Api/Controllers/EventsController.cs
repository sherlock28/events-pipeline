using Ingestion.Api.Interfaces;
using Ingestion.Api.Models;
using Ingestion.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ingestion.Api.Controllers;

[ApiController]
[Route("events")]
public class EventsController(IMessageProducer producer, ILogger<EventsController> logger) : ControllerBase
{
    private readonly IMessageProducer _producer = producer;
    private readonly ILogger<EventsController> _logger = logger;

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Event ev)
    {
        try
        {
            ev.CreatedAt = DateTime.UtcNow;
            _logger.LogInformation("Received event: {EventId}, Type: {EventType}, Source: {Source}, Actor: {ActorId}", 
                ev.Id, ev.EventType, ev.Source, ev.ActorId);

            await _producer.ProduceAsync(ev, ev.Id.ToString());
            _logger.LogInformation("Event {EventId} queued successfully", ev.Id);

            return Accepted($"/events/{ev.Id}", new { ev.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing event of type {EventType}", ev?.EventType);
            throw;
        }
    }
}
