using Axpo;
using PtWorker.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Services
{
    public sealed class PositionAggregator : IPositionAggregator
    {
        public IEnumerable<AggregatedPosition> Aggregate(IEnumerable<PowerTrade> trades)
        {
            return trades.SelectMany(t => t.Periods)
                         .GroupBy(p => p.Period)
                         .OrderBy(g => g.Key)
                         .Select(g => new AggregatedPosition
                         {
                             Period = g.Key,
                             LocalTime = GetLocalTime(g.Key),
                             Volume = g.Sum(x => x.Volume)
                         });
        }

        private static string GetLocalTime(int period)
        {
            var hour = (period + 22) % 24;
            return $"{hour:00}:00";
        }

    }
}