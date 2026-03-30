using Ingestion.Worker.Options;
using Ingestion.Worker.Repositories;
using Ingestion.Worker.Workers;
using Serilog;

namespace Ingestion.Worker.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BatchProcessingOptions>(configuration.GetSection(BatchProcessingOptions.SectionName));
        services.Configure<MessagingOptions>(configuration.GetSection(MessagingOptions.SectionName));

        services.AddScoped<IEventRepository, EventRepository>();

        services.AddHostedService<EventIngestionWorker>();

        services.AddSerilog((services, config) 
            => config.ReadFrom.Configuration(configuration).ReadFrom.Services(services));
    }
}
