using Axpo;
using PtWorker.Services;
using PtWorker.Settings;
using Serilog;

namespace PtWorker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            Log.Logger = new LoggerConfiguration()
                             .WriteTo.Console()
                             .WriteTo.File(
                                "logs/log-.txt",
                                rollingInterval: RollingInterval.Day)
                             .CreateLogger();

            builder.Services.AddSerilog();

            // Old method to load the configuration file, but it doesn't validate the settings on startup.
            //builder.Services.Configure<WorkerSettings>(builder.Configuration.GetSection(nameof(WorkerSettings)));

            // Thye configuration file is validated on startup, so we can be sure that the settings are valid when the worker starts.
            builder.Services.AddOptions<WorkerSettings>()
                            //.Bind(builder.Configuration.GetSection(nameof(WorkerSettings)))
                            .Bind(builder.Configuration.GetSection("WorkerSettings"))
                            .Validate(settings => settings.IntervalMinutes > 0, "IntervalMinutes must be greater than zero.")
                            .Validate(settings => !string.IsNullOrWhiteSpace(settings.OutputFolder), "OutputFolder cannot be empty.")
                            .ValidateOnStart();

            builder.Services.AddHostedService<Worker>();

            builder.Services.AddSingleton<IPowerTradingService, PowerTradingService>();
            builder.Services.AddSingleton<IPositionAggregator, PositionAggregator>();
            builder.Services.AddSingleton<ICsvExportService, CsvExportService>();

            var host = builder.Build();
            host.Run();
        }
    }
}
