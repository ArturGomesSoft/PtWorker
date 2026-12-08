using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Models
{
    /// <summary>
    /// Represents a row of CSV data containing a local time and volume, which will be used to export to Csv file.
    /// </summary>
    public sealed class CsvRow
    {
        public string LocalTime { get; set; } = string.Empty;
        public double Volume { get; set; }
    }
}
