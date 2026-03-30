using Ingestion.Api.Interfaces;
using Ingestion.Api.Options;
using Ingestion.Api.Services;
using Serilog;

namespace Ingestion.Api.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static void AddServices(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.Configure<MessagingOptions>(
            builder.Configuration.GetSection(MessagingOptions.SectionName));

        builder.Services.AddScoped<IMessageProducer, KafkaMessageProducer>();
    }
}
