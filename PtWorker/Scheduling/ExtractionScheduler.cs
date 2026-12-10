using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Scheduling
{
    public sealed class ExtractionScheduler
    {
        private readonly TimeSpan timeInterval;

        public ExtractionScheduler(int intervalMinutes)
        {
            if (intervalMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(intervalMinutes), "Interval must be greater than zero.");
            }
            timeInterval = TimeSpan.FromMinutes(intervalMinutes);
        }

        public TimeSpan GetNextExecution(TimeSpan previousExecution)
        {
            return previousExecution + timeInterval;
        }

        public TimeSpan GetRemainingDelay(TimeSpan nextExecution, TimeSpan elapsed)
        {
            var remaining = nextExecution - elapsed;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }
    }
}
