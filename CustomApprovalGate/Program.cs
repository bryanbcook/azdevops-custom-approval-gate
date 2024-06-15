using CustomApprovalCheck.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
      services.AddApplicationInsightsTelemetryWorkerService();
      services.ConfigureFunctionsApplicationInsights();
      services.AddSingleton<ITaskLoggerFactory, TaskLoggerFactory>();
      services.AddSingleton<ITaskReporterFactory, TaskReporterFactory>();
    })
    .ConfigureLogging(logging =>
    {
      logging.ClearProviders();
      logging.AddConsole();
      logging.AddApplicationInsights();
      logging.SetMinimumLevel(LogLevel.Information);
    })
    .Build();

host.Run();
