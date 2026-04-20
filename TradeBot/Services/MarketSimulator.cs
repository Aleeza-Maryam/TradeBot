using System;
using System.Collections.Generic;
using System.Threading;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Simulates market price movements with random fluctuations
    // Operates on a dedicated background thread
    // Now integrates with AlertService to check conditions on every tick
    public class MarketSimulator
    {
        private readonly Random _rng = new Random();
        private bool _isRunning;
        private Thread _backgroundThread;

        // Reference to AlertService used for evaluating stop-loss/take-profit on each tick
        private AlertService _alertService;
        private Portfolio _portfolio;

        private const double CryptoVolatility = 0.08; // Higher fluctuation for crypto
        private const double StockVolatility = 0.03;  // Lower fluctuation for stocks
        private const int TickIntervalMs = 5000;      // 5-second tick interval

        // Event fired whenever prices are updated
        public event Action<List<Asset>> OnPriceUpdate;

        // Event fired when a price alert condition is met (for UI notifications)
        public event Action<string> OnAlertTriggered;

        // Injects the AlertService into the simulator
        public void SetAlertService(AlertService alertService)
        {
            _alertService = alertService;
        }

        // Starts the market simulation process
        public void Start(Portfolio portfolio)
        {
            if (_isRunning) return;
            _isRunning = true;
            _portfolio = portfolio;

            _backgroundThread = new Thread(() =>
            {
                while (_isRunning)
                {
                    // Update current prices for all assets
                    SimulateOneTick(_portfolio);

                    // Raise price update event for UI or other subscribers
                    if (OnPriceUpdate != null)
                        OnPriceUpdate(_portfolio.GetAllAssets());

                    // Evaluate alerts if AlertService is configured
                    if (_alertService != null)
                    {
                        List<string> alertMessages = _alertService.CheckAndExecuteAlerts(_portfolio);

                        // Broadcast messages for each triggered alert
                        foreach (string msg in alertMessages)
                        {
                            if (OnAlertTriggered != null)
                                OnAlertTriggered(msg);
                        }
                    }

                    Thread.Sleep(TickIntervalMs);
                }
            });

            _backgroundThread.IsBackground = true;
            _backgroundThread.Start();
        }

        // Gracefully stops the market simulation
        public void Stop()
        {
            _isRunning = false;
        }

        public bool IsRunning
        {
            get { return _isRunning; }
        }

        // Updates the price of all assets in a single simulation tick
        // POLYMORPHISM: Iterates through List<Asset> applying specific logic based on type
        public void SimulateOneTick(Portfolio portfolio)
        {
            foreach (Asset asset in portfolio.GetAllAssets())
            {
                // Assign volatility based on asset type (Crypto vs. Stock)
                double volatility = asset is CryptoAsset
                    ? CryptoVolatility
                    : StockVolatility;

                // Calculate random change factor
                double changeFactor = 1 + ((_rng.NextDouble() * 2 - 1) * volatility);

                // Clamp changes to prevent extreme single-tick spikes or crashes
                if (changeFactor < 0.85) changeFactor = 0.85;
                if (changeFactor > 1.15) changeFactor = 1.15;

                decimal newPrice = asset.CurrentPrice * (decimal)changeFactor;

                // Ensure price never hits zero or negative
                asset.CurrentPrice = newPrice < 0.0001m ? 0.0001m : newPrice;
                asset.LastUpdated = DateTime.UtcNow;
            }
        }

        // Generates a quick text-based snapshot of the live market
        // POLYMORPHISM: Calls GetMarketUpdate() which varies by specific asset implementation
        public string GetMarketSnapshot(Portfolio portfolio)
        {
            var lines = new System.Text.StringBuilder();
            lines.AppendLine("=== LIVE MARKET SNAPSHOT ===");
            foreach (Asset asset in portfolio.GetAllAssets())
                lines.AppendLine("  " + asset.GetMarketUpdate());

            return lines.ToString();
        }
    }
}