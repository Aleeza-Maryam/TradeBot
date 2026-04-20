using System;
using System.Collections.Generic;
using System.Linq;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Saves the price history for every asset
    // The market simulation updates this on every tick
    public class PriceHistoryService
    {
        // Stores prices for each asset
        // Key = Symbol (e.g., BTC, AAPL), Value = List of recorded price points
        private Dictionary<string, List<PricePoint>> _history
            = new Dictionary<string, List<PricePoint>>();

        // Maximum number of ticks to store in memory
        private const int MaxHistory = 20;

        // Records the price for a single tick
        public void RecordPrice(string symbol, decimal price)
        {
            // Initialize the list if the symbol is being recorded for the first time
            if (!_history.ContainsKey(symbol))
                _history[symbol] = new List<PricePoint>();

            // Save the current price point
            _history[symbol].Add(new PricePoint
            {
                Price = price,
                Timestamp = DateTime.UtcNow
            });

            // Remove the oldest history record if the limit is exceeded
            if (_history[symbol].Count > MaxHistory)
                _history[symbol].RemoveAt(0);
        }

        // Records current prices for all assets in the portfolio simultaneously
        public void RecordAllPrices(Portfolio portfolio)
        {
            // POLYMORPHISM: Iterates through the List<Asset> regardless of specific type
            foreach (Asset asset in portfolio.GetAllAssets())
                RecordPrice(asset.Symbol, asset.CurrentPrice);
        }

        // Retrieves the full history for a specific asset
        public List<PricePoint> GetHistory(string symbol)
        {
            if (_history.ContainsKey(symbol))
                return _history[symbol];
            return new List<PricePoint>();
        }

        // Returns a list of all symbols currently being tracked
        public List<string> GetAllSymbols()
        {
            return new List<string>(_history.Keys);
        }

        // Calculates the highest price reached in the current history window
        public decimal GetHighPrice(string symbol)
        {
            var history = GetHistory(symbol);
            if (history.Count == 0) return 0;

            decimal high = history[0].Price;
            foreach (var p in history)
                if (p.Price > high) high = p.Price;

            return high;
        }

        // Calculates the lowest price reached in the current history window
        public decimal GetLowPrice(string symbol)
        {
            var history = GetHistory(symbol);
            if (history.Count == 0) return 0;

            decimal low = history[0].Price;
            foreach (var p in history)
                if (p.Price < low) low = p.Price;

            return low;
        }

        // Gets the most recent recorded price
        public decimal GetLastPrice(string symbol)
        {
            var history = GetHistory(symbol);
            if (history.Count == 0) return 0;
            return history[history.Count - 1].Price;
        }

        // Gets the first price in the history window (used to calculate % change)
        public decimal GetFirstPrice(string symbol)
        {
            var history = GetHistory(symbol);
            if (history.Count == 0) return 0;
            return history[0].Price;
        }
    }

    // Represents a single point in time for an asset's valuation
    public class PricePoint
    {
        public decimal Price { get; set; }
        public DateTime Timestamp { get; set; }
    }
}