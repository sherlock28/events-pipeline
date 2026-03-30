using Serilog;
using Ingestion.Worker.Workers;
using Ingestion.Worker.Extensions;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddServices(builder.Configuration);

try
{
    Log.Information("Starting Ingestion.Worker");

    var host = builder.Build();
    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Worker terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
