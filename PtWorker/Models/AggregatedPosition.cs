using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Models
{
    public sealed class AggregatedPosition
    {
        public int Period { get; set; }
        public string LocalTime { get; set; } = string.Empty;
        public double Volume { get; set; }
    }
  
}
