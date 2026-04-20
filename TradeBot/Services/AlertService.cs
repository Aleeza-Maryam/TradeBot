using System;
using System.Collections.Generic;
using System.Linq;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Manages Stop Loss and Take Profit alerts
    // Works in conjunction with the Market simulation to automate risk management
    public class AlertService
    {
        private readonly TradingEngine _tradingEngine;

        // Stores all active alerts in memory for the current session
        private List<PriceAlert> _alerts = new List<PriceAlert>();
        private int _nextId = 1;

        public AlertService(TradingEngine tradingEngine)
        {
            _tradingEngine = tradingEngine;
        }

        // Adds a new price alert to the service
        public Tuple<bool, string> AddAlert(
            Portfolio portfolio,
            string symbol,
            AlertType type,
            decimal targetPrice,
            decimal quantityToSell)
        {
            // Validation: Ensure the asset exists in the user's portfolio
            Asset asset = portfolio.GetAllAssets()
                .FirstOrDefault(a => a.Symbol == symbol.ToUpper());

            if (asset == null)
                return Tuple.Create(false,
                    symbol + " is not in your portfolio.");

            // Validation: Ensure quantity is a positive value
            if (quantityToSell <= 0)
                return Tuple.Create(false,
                    "Quantity must be a positive value.");

            // Validation: Ensure the user owns enough units to set the alert
            if (quantityToSell > asset.Quantity)
                return Tuple.Create(false,
                    string.Format(
                        "Insufficient quantity. You currently own: {0}",
                        asset.Quantity));

            // Validation: Ensure target price is valid
            if (targetPrice <= 0)
                return Tuple.Create(false,
                    "Target price must be a positive value.");

            // Validation: Stop Loss must be set below current market price
            if (type == AlertType.StopLoss && targetPrice >= asset.CurrentPrice)
                return Tuple.Create(false,
                    string.Format(
                        "Stop Loss price must be lower than current price. " +
                        "Current: ${0:F2}",
                        asset.CurrentPrice));

            // Validation: Take Profit must be set above current market price
            if (type == AlertType.TakeProfit && targetPrice <= asset.CurrentPrice)
                return Tuple.Create(false,
                    string.Format(
                        "Take Profit price must be higher than current price. " +
                        "Current: ${0:F2}",
                        asset.CurrentPrice));

            // Create and initialize the alert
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

            string typeStr = type == AlertType.StopLoss ? "Stop Loss" : "Take Profit";

            return Tuple.Create(true,
                string.Format(
                    "{0} alert set successfully! {1} @ ${2:F2}",
                    typeStr, symbol.ToUpper(), targetPrice));
        }

        // Deactivates an alert by its ID
        public Tuple<bool, string> RemoveAlert(int alertId)
        {
            PriceAlert alert = _alerts
                .FirstOrDefault(a => a.Id == alertId && a.IsActive);

            if (alert == null)
                return Tuple.Create(false, "Alert not found or already inactive.");

            alert.IsActive = false;
            return Tuple.Create(true, "Alert removed successfully.");
        }

        // Retrieves all active alerts for a specific portfolio
        public List<PriceAlert> GetActiveAlerts(int portfolioId)
        {
            return _alerts
                .Where(a => a.PortfolioId == portfolioId && a.IsActive)
                .ToList();
        }

        // Method called by MarketSimulator on every tick
        // Evaluates market conditions and executes trades if targets are met
        public List<string> CheckAndExecuteAlerts(Portfolio portfolio)
        {
            var messages = new List<string>();

            // Process only currently active alerts for this portfolio
            var activeAlerts = _alerts
                .Where(a => a.PortfolioId == portfolio.Id && a.IsActive)
                .ToList();

            foreach (PriceAlert alert in activeAlerts)
            {
                Asset asset = portfolio.GetAllAssets()
                    .FirstOrDefault(a => a.Symbol == alert.AssetSymbol);

                if (asset == null) continue;

                bool conditionMet = false;

                // Stop Loss Logic: Trigger if price drops to or below target
                if (alert.Type == AlertType.StopLoss &&
                    asset.CurrentPrice <= alert.TargetPrice)
                {
                    conditionMet = true;
                }

                // Take Profit Logic: Trigger if price rises to or above target
                if (alert.Type == AlertType.TakeProfit &&
                    asset.CurrentPrice >= alert.TargetPrice)
                {
                    conditionMet = true;
                }

                // Execute trade if condition is met
                if (conditionMet)
                {
                    // Ensure we don't try to sell more than currently owned (safety check)
                    decimal sellQty = Math.Min(alert.QuantityToSell, asset.Quantity);

                    if (sellQty > 0)
                    {
                        // Execute the sell order via TradingEngine
                        var result = _tradingEngine.Sell(
                            portfolio,
                            alert.AssetSymbol,
                            sellQty);

                        string typeStr = alert.Type == AlertType.StopLoss ? "STOP LOSS" : "TAKE PROFIT";

                        if (result.Item1)
                        {
                            messages.Add(string.Format(
                                "!! {0} TRIGGERED !! Sold {1} units of {2} @ ${3:F2} — {4}",
                                typeStr,
                                sellQty,
                                alert.AssetSymbol,
                                asset.CurrentPrice,
                                result.Item2));
                        }
                    }

                    // Deactivate the alert after it has been triggered once
                    alert.IsActive = false;
                }
            }

            return messages;
        }
    }
}