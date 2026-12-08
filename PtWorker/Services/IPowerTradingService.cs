using Axpo;
using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Services
{
    /// <summary>
    /// Responsible for calling the library and fetch the trades from it.
    /// </summary>
    /// <remarks>
    /// For implementation details, please refer to the <seealso cref="PowerTradingService" /> class.
    /// </remarks>
    public interface IPowerTradingService
    {
        Task<IEnumerable<PowerTrade>> GetTradesAsync(DateTime tradingDate);
    }
}
