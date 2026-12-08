using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Models
{
    public sealed class CsvRow
    {
        public string LocalTime { get; set; } = string.Empty;
        public double Volume { get; set; }
    }
}
