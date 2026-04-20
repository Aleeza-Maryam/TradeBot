using System;
using System.Collections.Generic;
using System.Linq;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Portfolio ki performance calculate karta hai
    // Profit/Loss, Best/Worst performer yahan se aata hai
    public class AnalyticsService
    {
        // Har asset ka invested amount nikalna
        // Transactions se calculate hoga
        private decimal GetInvestedAmount(Portfolio portfolio, string symbol)
        {
            decimal totalInvested = 0;
            decimal totalQuantity = 0;

            // Saari buy transactions dhundho is asset ki
            var buyTransactions = portfolio.Transactions
                .Where(t => t.AssetSymbol == symbol
                         && t.Type == TransactionType.Buy)
                .ToList();

            // Saari sell transactions dhundho
            var sellTransactions = portfolio.Transactions
                .Where(t => t.AssetSymbol == symbol
                         && t.Type == TransactionType.Sell)
                .ToList();

            // Total invested calculate karo
            foreach (Transaction tx in buyTransactions)
                totalInvested += tx.TotalCost;

            // Jo bech diya uska amount wapas karo
            foreach (Transaction tx in sellTransactions)
                totalInvested -= tx.TotalCost;

            // Agar kuch invested nahi toh 0 return karo
            if (totalInvested < 0) totalInvested = 0;

            return totalInvested;
        }

        // Ek asset ki analytics
        public AssetAnalytics GetAssetAnalytics(Portfolio portfolio, Asset asset)
        {
            decimal invested = GetInvestedAmount(portfolio, asset.Symbol);
            decimal currentValue = asset.CalculateValue();
            decimal profitLoss = currentValue - invested;
            decimal profitLossPercent = 0;

            if (invested > 0)
                profitLossPercent = (profitLoss / invested) * 100;

            return new AssetAnalytics
            {
                Symbol = asset.Symbol,
                AssetType = asset.AssetType,
                InvestedAmount = invested,
                CurrentValue = currentValue,
                ProfitLoss = profitLoss,
                ProfitLossPercent = profitLossPercent
            };
        }

        // Poori portfolio ki analytics
        public PortfolioAnalytics GetPortfolioAnalytics(Portfolio portfolio)
        {
            var assetAnalyticsList = new List<AssetAnalytics>();

            // Har asset ki analytics nikalo
            // POLYMORPHISM: List<Asset> loop
            foreach (Asset asset in portfolio.GetAllAssets())
            {
                // Sirf woh assets jinka quantity > 0 hai
                if (asset.Quantity > 0)
                {
                    var analytics = GetAssetAnalytics(portfolio, asset);
                    assetAnalyticsList.Add(analytics);
                }
            }

            // Total invested
            decimal totalInvested = 0;
            foreach (var a in assetAnalyticsList)
                totalInvested += a.InvestedAmount;

            // Total current value
            decimal totalCurrentValue = 0;
            foreach (var a in assetAnalyticsList)
                totalCurrentValue += a.CurrentValue;

            // Total profit/loss
            decimal totalProfitLoss = totalCurrentValue - totalInvested;

            // Total profit/loss percent
            decimal totalProfitLossPercent = 0;
            if (totalInvested > 0)
                totalProfitLossPercent = (totalProfitLoss / totalInvested) * 100;

            // Best performer
            AssetAnalytics bestPerformer = null;
            AssetAnalytics worstPerformer = null;

            if (assetAnalyticsList.Count > 0)
            {
                // Sabse zyada profit wala
                bestPerformer = assetAnalyticsList
                    .OrderByDescending(a => a.ProfitLossPercent)
                    .First();

                // Sabse zyada loss wala
                worstPerformer = assetAnalyticsList
                    .OrderBy(a => a.ProfitLossPercent)
                    .First();
            }

            return new PortfolioAnalytics
            {
                TotalInvested = totalInvested,
                TotalCurrentValue = totalCurrentValue,
                TotalProfitLoss = totalProfitLoss,
                TotalProfitLossPercent = totalProfitLossPercent,
                AssetAnalytics = assetAnalyticsList,
                BestPerformer = bestPerformer,
                WorstPerformer = worstPerformer
            };
        }
    }

    // Ek asset ki analytics ka data
    public class AssetAnalytics
    {
        public string Symbol { get; set; }
        public string AssetType { get; set; }
        public decimal InvestedAmount { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal ProfitLoss { get; set; }
        public decimal ProfitLossPercent { get; set; }
    }

    // Poori portfolio ki analytics ka data
    public class PortfolioAnalytics
    {
        public decimal TotalInvested { get; set; }
        public decimal TotalCurrentValue { get; set; }
        public decimal TotalProfitLoss { get; set; }
        public decimal TotalProfitLossPercent { get; set; }
        public List<AssetAnalytics> AssetAnalytics { get; set; }
        public AssetAnalytics BestPerformer { get; set; }
        public AssetAnalytics WorstPerformer { get; set; }
    }
}