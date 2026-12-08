using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Settings
{
    public sealed class WorkerSettings
    {
        public int IntervalMinutes { get; set; } = 5;

        public string OutputFolder { get; set; } = "Output";
    }
}
