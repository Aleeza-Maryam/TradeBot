using System;
using System.Collections.Generic;
using System.Linq;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Stop Loss aur Take Profit alerts manage karta hai
    // Market simulation ke saath milke kaam karta hai
    public class AlertService
    {
        private readonly TradingEngine _tradingEngine;

        // Saare active alerts yahan store honge
        // DB mein nahi — memory mein (session ke liye)
        private List<PriceAlert> _alerts = new List<PriceAlert>();
        private int _nextId = 1;

        public AlertService(TradingEngine tradingEngine)
        {
            _tradingEngine = tradingEngine;
        }

        // Naya alert add karo
        public Tuple<bool, string> AddAlert(
            Portfolio portfolio,
            string symbol,
            AlertType type,
            decimal targetPrice,
            decimal quantityToSell)
        {
            // Asset check karo — portfolio mein hai?
            Asset asset = portfolio.GetAllAssets()
                .FirstOrDefault(a => a.Symbol == symbol.ToUpper());

            if (asset == null)
                return Tuple.Create(false,
                    symbol + " aapke portfolio mein nahi hai");

            // Quantity check karo
            if (quantityToSell <= 0)
                return Tuple.Create(false,
                    "Quantity positive honi chahiye");

            if (quantityToSell > asset.Quantity)
                return Tuple.Create(false,
                    string.Format(
                        "Itni quantity nahi hai. Aapke paas: {0}",
                        asset.Quantity));

            // Price check karo
            if (targetPrice <= 0)
                return Tuple.Create(false,
                    "Target price positive honi chahiye");

            // Stop Loss — target price current se kam hona chahiye
            if (type == AlertType.StopLoss && targetPrice >= asset.CurrentPrice)
                return Tuple.Create(false,
                    string.Format(
                        "Stop Loss price current price se kam honi chahiye. " +
                        "Current: ${0:F2}",
                        asset.CurrentPrice));

            // Take Profit — target price current se zyada hona chahiye
            if (type == AlertType.TakeProfit && targetPrice <= asset.CurrentPrice)
                return Tuple.Create(false,
                    string.Format(
                        "Take Profit price current price se zyada honi chahiye. " +
                        "Current: ${0:F2}",
                        asset.CurrentPrice));

            // Alert banao
            var alert = new PriceAlert
            {
                Id = _nextId++,
                PortfolioId = portfolio.Id,
                AssetSymbol = symbol.ToUpper(),
                Type = type,
                TargetPrice = targetPrice,
                QuantityToSell = quantityToSell,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _alerts.Add(alert);

            string typeStr = type == AlertType.StopLoss
                ? "Stop Loss"
                : "Take Profit";

            return Tuple.Create(true,
                string.Format(
                    "{0} alert set ho gaya! {1} @ ${2:F2}",
                    typeStr, symbol.ToUpper(), targetPrice));
        }

        // Alert delete karo
        public Tuple<bool, string> RemoveAlert(int alertId)
        {
            PriceAlert alert = _alerts
                .FirstOrDefault(a => a.Id == alertId && a.IsActive);

            if (alert == null)
                return Tuple.Create(false, "Alert nahi mila");

            alert.IsActive = false;
            return Tuple.Create(true, "Alert remove ho gaya");
        }

        // Saare active alerts dekho
        public List<PriceAlert> GetActiveAlerts(int portfolioId)
        {
            return _alerts
                .Where(a => a.PortfolioId == portfolioId && a.IsActive)
                .ToList();
        }

        // Yeh method MarketSimulator har tick pe call karega
        // Prices check karega aur condition match hone pe sell karega
        public List<string> CheckAndExecuteAlerts(Portfolio portfolio)
        {
            // Jo messages generate honge — console pe dikhane ke liye
            var messages = new List<string>();

            // Sirf active alerts check karo
            var activeAlerts = _alerts
                .Where(a => a.PortfolioId == portfolio.Id && a.IsActive)
                .ToList();

            foreach (PriceAlert alert in activeAlerts)
            {
                // Asset dhundho
                Asset asset = portfolio.GetAllAssets()
                    .FirstOrDefault(a => a.Symbol == alert.AssetSymbol);

                if (asset == null) continue;

                bool conditionMet = false;

                // Stop Loss: price target se neeche gayi?
                if (alert.Type == AlertType.StopLoss &&
                    asset.CurrentPrice <= alert.TargetPrice)
                {
                    conditionMet = true;
                }

                // Take Profit: price target se upar gayi?
                if (alert.Type == AlertType.TakeProfit &&
                    asset.CurrentPrice >= alert.TargetPrice)
                {
                    conditionMet = true;
                }

                // Condition match hui toh sell karo
                if (conditionMet)
                {
                    // Kitni quantity sell karni hai
                    decimal sellQty = Math.Min(
                        alert.QuantityToSell,
                        asset.Quantity);

                    if (sellQty > 0)
                    {
                        // TradingEngine se sell karo
                        var result = _tradingEngine.Sell(
                            portfolio,
                            alert.AssetSymbol,
                            sellQty);

                        string typeStr = alert.Type == AlertType.StopLoss
                            ? "STOP LOSS"
                            : "TAKE PROFIT";

                        if (result.Item1)
                        {
                            messages.Add(string.Format(
                                "!! {0} TRIGGERED !! {1} {2} units " +
                                "@ ${3:F2} — {4}",
                                typeStr,
                                alert.AssetSymbol,
                                sellQty,
                                asset.CurrentPrice,
                                result.Item2));
                        }
                    }

                    // Alert band karo — ek baar trigger ho gaya
                    alert.IsActive = false;
                }
            }

            return messages;
        }
    }
}