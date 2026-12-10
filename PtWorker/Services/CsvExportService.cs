using Microsoft.Extensions.Options;
using PtWorker.Models;
using PtWorker.Settings;
using System.Globalization;

namespace PtWorker.Services
{
    /// <summary>
    /// Exports aggregated positions to a CSV file. Implemetation of the interface <seealso cref="ICsvExportService" />.
    /// </summary>
    /// <param name="options">The worker settings used to determine the CSV output folder.</param>
    public sealed class CsvExportService(IOptions<WorkerSettings> options) : ICsvExportService
    {
        private readonly WorkerSettings settings = options.Value;

        /// <summary>
        /// Exports aggregated positions to a CSV file.
        /// </summary>
        /// <remarks>The CSV contains a "Local Time,Volume" header and uses invariant culture for
        /// three-decimal volume formatting.</remarks>
        /// <param name="positions">The aggregated positions to export.</param>
        /// <param name="cancellationToken">A token that can be used to cancel the export.</param>
        /// <returns>The full path of the exported CSV file.</returns>
        public async Task<string> ExportAsync(IEnumerable<AggregatedPosition> positions, CancellationToken cancellationToken = default)
        {
            // If the folder already exists, it will not throw an exception, so we can safely call this method.
            Directory.CreateDirectory(settings.OutputFolder);

            // Path and Filename according the requirements
            var fileName = $"PowerPosition_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            var filePath = Path.Combine(settings.OutputFolder, fileName);

            // Write the CSV file
            await using var writer = new StreamWriter(filePath);
            // Here goes the header, as specified in the requirements
            await writer.WriteLineAsync("Local Time,Volume");
            // Each line is a CSV row with the local time and the aggregated volume for that period
            foreach (var position in positions)
            {
                // Write the local time and volume, formatted to 2 decimal places, using invariant culture
                // to ensure consistent formatting regardless of the system's locale.
                await writer.WriteLineAsync($"{position.LocalTime},{position.Volume.ToString("F2", CultureInfo.InvariantCulture)}");
            }
            return filePath;
        }
    }
}
