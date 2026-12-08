using Axpo;
using PtWorker.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Services
{
    public interface IPositionAggregator
    {
        IEnumerable<AggregatedPosition> Aggregate(IEnumerable<PowerTrade> trades);
    }
}
