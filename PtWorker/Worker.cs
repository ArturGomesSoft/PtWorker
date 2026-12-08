using Microsoft.Extensions.Options;
using PtWorker.Services;
using PtWorker.Settings;
using System.Runtime;

namespace PtWorker
{
    public class Worker(ILogger<Worker> logger,
                        IOptions<WorkerSettings> options,
                        IPowerTradingService powerTradingService,
                        IPositionAggregator positionAggregator,
                        ICsvExportService csvExportService) : BackgroundService
    {
        private readonly WorkerSettings settings = options.Value;

        // Only one copy of this TimeZoneInfo is needed, so we can make it static to avoid creating a new instance every time the worker runs.
        private static readonly TimeZoneInfo LondonTimeZone = TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time");

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            // This information could be logged in the constructor, but we want to log it when the worker starts running,
            // so that we can see the settings that were used for this run.
            logger.LogInformation("Worker started");
            string pluralMinutes = settings.IntervalMinutes > 1 ? "minutes" : "minute";
            logger.LogInformation("Interval: {IntervalMinutes} {pluralMinutes}", settings.IntervalMinutes, pluralMinutes);
            logger.LogInformation("Output folder: {OutputFolder}", settings.OutputFolder);

            try
            {
                // Run the extraction process in a loop until the worker is stopped
                while (!stoppingToken.IsCancellationRequested)
                {
                    // Load the data from the API and process it
                    //logger.LogInformation("Worker start running at: {time}", DateTimeOffset.Now);
                    await RunExtraction(stoppingToken);
                    //logger.LogInformation("Worker finished running at: {time}", DateTimeOffset.Now);
                    //logger.LogInformation("Worker will run again in {interval} {minutes}", settings.IntervalMinutes, pluralMinutes);

                    // Wait for the specified interval before running again
                    await Task.Delay(TimeSpan.FromMinutes(settings.IntervalMinutes), stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                //logger.LogInformation("Worker shutdown requested.");
            }
        }

        private async Task RunExtraction(CancellationToken stoppingToken)
        {
            try
            {
                // We have to be sure that the day is correct for the London timezone,
                // as the API expects the date in that timezone.
                var londonNow = TimeZoneInfo.ConvertTime(DateTime.UtcNow, LondonTimeZone);
                var tradingDate = londonNow.Date;

                // Reading trades from the API and aggregating them according the specifications
                var trades = await powerTradingService.GetTradesAsync(tradingDate);
                if (trades == null || !trades.Any())
                {
                    logger.LogInformation("No trades found for trading date {TradingDate:yyyy-MM-dd}", tradingDate);
                    return;
                }
                var pluralTrades = trades.Count() == 1 ? "trade" : "trades";
                logger.LogInformation("Retrieved {TradeCount} {trades} for trading date {TradingDate:yyyy-MM-dd}", trades.Count(), pluralTrades, tradingDate);
                var positions = positionAggregator.Aggregate(trades);
                var fileName = await csvExportService.ExportAsync(positions, stoppingToken);

                logger.LogInformation("CSV generated: {File}", fileName);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while running the extraction.");
            }
            await Task.CompletedTask;
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Worker is stopping.");
            await base.StopAsync(cancellationToken);
        }

    }
}
