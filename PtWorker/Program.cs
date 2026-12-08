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

            builder.Services.Configure<WorkerSettings>(builder.Configuration.GetSection(nameof(WorkerSettings)));

            builder.Services.AddHostedService<Worker>();

            builder.Services.AddSingleton<IPowerTradingService, PowerTradingService>();
            builder.Services.AddSingleton<IPositionAggregator, PositionAggregator>();
            builder.Services.AddSingleton<ICsvExportService, CsvExportService>();

            var host = builder.Build();
            host.Run();
        }
    }
}
