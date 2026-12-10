using Microsoft.Extensions.Options;
using PtWorker.Scheduling;
using PtWorker.Services;
using PtWorker.Settings;
using System.Diagnostics;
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
            logger.LogInformation("Worker started");
            string pluralMinutes = settings.IntervalMinutes == 1 ? "minute" : "minutes";
            logger.LogInformation("Interval: {IntervalMinutes} {PluralMinutes}", settings.IntervalMinutes, pluralMinutes);
            logger.LogInformation("Output folder: {OutputFolder}", Path.GetFullPath(settings.OutputFolder));

            // Generate a scheduler so we cab guarantie that no extraction is missed, as stated in the specs.            
            var scheduler = new ExtractionScheduler(settings.IntervalMinutes);

            // A stop watch avoids problems with system clock changes (an admin can change the system clock).
            var clock = Stopwatch.StartNew();

            // First extraction is scheduled immediately.
            var nextExecution = TimeSpan.Zero;

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var remaining = scheduler.GetRemainingDelay(nextExecution, clock.Elapsed);
                    if (remaining > TimeSpan.Zero)
                    {
                        await Task.Delay(remaining, stoppingToken);
                    }
                    else if (nextExecution > TimeSpan.Zero)
                    {
                        var delay = clock.Elapsed - nextExecution;
                        logger.LogWarning("Scheduled extraction is {DelaySeconds:F1} seconds late", delay.TotalSeconds);
                    }

                    stoppingToken.ThrowIfCancellationRequested();

                    await RunExtraction(stoppingToken);

                    // Advance from the previous scheduled time, not from the extraction completion time.
                    nextExecution = scheduler.GetNextExecution(nextExecution);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // Normal shutdown.
            }
        }
        private async Task RunExtraction(CancellationToken stoppingToken)
        {
            const int maxAttempts = 3;
            var retryDelay = TimeSpan.FromSeconds(5);

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                stoppingToken.ThrowIfCancellationRequested();

                try
                {
                    await ExecuteExtraction(stoppingToken);
                    // Extraction finished successfully.
                    return;
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    // Throw cancellation to the caller (ExecuteAsync).
                    throw;
                }
                catch (Exception ex)
                {
                    // We should attempt again to make the extraction, since the specs say "It is not acceptable to miss a scheduled extract."
                    // Log the exception and retry if we haven't reached the maximum number of attempts.
                    if (attempt == maxAttempts)
                    {
                        logger.LogError(ex, "Extraction failed after {MaxAttempts} attempts.", maxAttempts);
                        return;
                    }

                    logger.LogWarning(ex, "Extraction attempt {Attempt}/{MaxAttempts} failed. " +
                                      "Retrying in {RetrySeconds} seconds.",
                                      attempt, maxAttempts, retryDelay.TotalSeconds);

                    await Task.Delay(retryDelay, stoppingToken);
                }
            }
        }

        private async Task ExecuteExtraction(CancellationToken stoppingToken)
        {
            // We have to be sure that the day is correct for the London timezone,
            // as the API expects the date in that timezone.
            var londonNow = TimeZoneInfo.ConvertTime(DateTime.UtcNow, LondonTimeZone);

            var tradingDate = londonNow.Date;

            // Reading trades from the API and aggregating them according to the specifications.
            var trades = await powerTradingService.GetTradesAsync(tradingDate);

            stoppingToken.ThrowIfCancellationRequested();

            if (trades == null || !trades.Any())
            {
                logger.LogInformation("No trades found for trading date {TradingDate:yyyy-MM-dd}", tradingDate);
                return;
            }

            var tradeList = trades.ToList();

            var pluralTrades = tradeList.Count == 1 ? "trade" : "trades";
            logger.LogInformation("Retrieved {TradeCount} {TradeWord} for trading date {TradingDate:yyyy-MM-dd}",
                                   tradeList.Count, pluralTrades, tradingDate);

            // Aggregate the trades into positions and export them to a CSV file.
            var positions = positionAggregator.Aggregate(tradeList);
            var fileName = await csvExportService.ExportAsync(positions, stoppingToken);

            logger.LogInformation("CSV generated: {File}", fileName);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Worker is stopping.");
            await base.StopAsync(cancellationToken);
        }

    }
}
