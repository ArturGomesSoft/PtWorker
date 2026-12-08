using Axpo;
using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorker.Services
{
    /// <summary>
    /// Implementation of the interface <seealso cref="IPowerTradingService" /> which fetch the trades from the power service.
    /// </summary>
    public sealed class PowerTradingService : IPowerTradingService
    {
        private readonly PowerService powerService = new();

        public async Task<IEnumerable<PowerTrade>> GetTradesAsync(DateTime tradingDate)
        {
            return await powerService.GetTradesAsync(tradingDate);
        }

    }
}
