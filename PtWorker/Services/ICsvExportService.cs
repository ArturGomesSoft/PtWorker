using PtWorker.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Services
{
    /// <summary>
    /// Responsible for exporting aggregated positions to a CSV file.
    /// </summary>
    /// <remarks>
    /// For implementation details, please refer to the <seealso cref="CsvExportService" /> class.
    /// </remarks>
    public interface ICsvExportService
    {
        Task<string> ExportAsync(IEnumerable<AggregatedPosition> positions, CancellationToken cancellationToken = default);
    }
}
