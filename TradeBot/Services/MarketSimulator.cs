using System;
using System.Collections.Generic;
using System.Threading;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Prices ko random upar neeche karta hai
    // Background thread mein chalta hai
    public class MarketSimulator
    {
        private readonly Random _rng = new Random();
        private bool _isRunning;
        private Thread _backgroundThread;

        // Crypto zyada volatile hoti hai stocks se
        private const double CryptoVolatility = 0.08;
        private const double StockVolatility = 0.03;
        private const int TickIntervalMs = 5000; // Har 5 second mein update

        // Jab price update ho toh yeh event fire hoga
        public event Action<List<Asset>> OnPriceUpdate;

        // Market simulation start karo
        public void Start(Portfolio portfolio)
        {
            if (_isRunning) return;
            _isRunning = true;

            _backgroundThread = new Thread(() =>
            {
                while (_isRunning)
                {
                    SimulateOneTick(portfolio);

                    // Event fire karo — UI update ho sake
                    if (OnPriceUpdate != null)
                        OnPriceUpdate(portfolio.GetAllAssets());

                    Thread.Sleep(TickIntervalMs);
                }
            });

            // Background thread — app band ho toh yeh bhi band ho
            _backgroundThread.IsBackground = true;
            _backgroundThread.Start();
        }

        // Market simulation band karo
        public void Stop()
        {
            _isRunning = false;
        }

        public bool IsRunning
        {
            get { return _isRunning; }
        }

        // Ek tick mein saari assets ki prices change karo
        // POLYMORPHISM: List<Asset> loop — har asset apna price update karta hai
        public void SimulateOneTick(Portfolio portfolio)
        {
            foreach (Asset asset in portfolio.GetAllAssets())
            {
                double volatility = asset is CryptoAsset
                    ? CryptoVolatility
                    : StockVolatility;

                double changeFactor = 1 + ((_rng.NextDouble() * 2 - 1) * volatility);

                // Max 15% upar ya neeche ja sakta hai ek tick mein
                if (changeFactor < 0.85) changeFactor = 0.85;
                if (changeFactor > 1.15) changeFactor = 1.15;

                decimal newPrice = asset.CurrentPrice * (decimal)changeFactor;

                // Price kabhi zero nahi hogi
                asset.CurrentPrice = newPrice < 0.0001m ? 0.0001m : newPrice;
                asset.LastUpdated = DateTime.UtcNow;
            }
        }

        // Market ka snapshot — display ke liye
        // POLYMORPHISM: GetMarketUpdate() har asset type mein alag hai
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