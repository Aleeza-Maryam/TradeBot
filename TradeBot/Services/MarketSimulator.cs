using System;
using System.Collections.Generic;
using System.Threading;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Randomly fluctuates prices to simulate market movement
    // Runs on a background thread
    public class MarketSimulator
    {
        private readonly Random _rng = new Random();
        private bool _isRunning;
        private Thread _backgroundThread;

        // Crypto is generally more volatile than stocks
        private const double CryptoVolatility = 0.08;
        private const double StockVolatility = 0.03;
        private const int TickIntervalMs = 5000; // Updates every 5 seconds

        // Event triggered whenever prices are updated
        public event Action<List<Asset>> OnPriceUpdate;

        // Starts the market simulation
        public void Start(Portfolio portfolio)
        {
            if (_isRunning) return;
            _isRunning = true;

            _backgroundThread = new Thread(() =>
            {
                while (_isRunning)
                {
                    SimulateOneTick(portfolio);

                    // Fire the event to allow UI updates
                    if (OnPriceUpdate != null)
                        OnPriceUpdate(portfolio.GetAllAssets());

                    Thread.Sleep(TickIntervalMs);
                }
            });

            // Set as background thread so it terminates when the application closes
            _backgroundThread.IsBackground = true;
            _backgroundThread.Start();
        }

        // Stops the market simulation
        public void Stop()
        {
            _isRunning = false;
        }

        public bool IsRunning
        {
            get { return _isRunning; }
        }

        // Changes the prices of all assets in a single tick
        // POLYMORPHISM: Loops through List<Asset> — each asset updates its own price
        public void SimulateOneTick(Portfolio portfolio)
        {
            foreach (Asset asset in portfolio.GetAllAssets())
            {
                double volatility = asset is CryptoAsset
                    ? CryptoVolatility
                    : StockVolatility;

                double changeFactor = 1 + ((_rng.NextDouble() * 2 - 1) * volatility);

                // Caps price movement to a maximum of 15% up or down per tick
                if (changeFactor < 0.85) changeFactor = 0.85;
                if (changeFactor > 1.15) changeFactor = 1.15;

                decimal newPrice = asset.CurrentPrice * (decimal)changeFactor;

                // Ensure price never drops to zero
                asset.CurrentPrice = newPrice < 0.0001m ? 0.0001m : newPrice;
                asset.LastUpdated = DateTime.UtcNow;
            }
        }

        // Generates a snapshot of the market for display purposes
        // POLYMORPHISM: GetMarketUpdate() is implemented differently for each asset type
        public string GetMarketSnapshot(Portfolio portfolio)
        {
            var lines = new System.Text.StringBuilder();
            lines.AppendLine("=== LIVE MARKET ===");

            foreach (Asset asset in portfolio.GetAllAssets())
                lines.AppendLine("  " + asset.GetMarketUpdate());

            return lines.ToString();
        }
    }
}