using System;
using System.Linq;
using TradeBot.Interfaces;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Buy and Sell executions are handled here
    // Balance checks, fee calculations, and database updates — all happen here
    public class TradingEngine
    {
        private readonly IPortfolioRepository _portfolioRepo;
        private readonly ITransactionRepository _transactionRepo;

        public TradingEngine(
            IPortfolioRepository portfolioRepo,
            ITransactionRepository transactionRepo)
        {
            _portfolioRepo = portfolioRepo;
            _transactionRepo = transactionRepo;
        }

        // Purchasing an Asset
        public Tuple<bool, string, Transaction> Buy(
           Portfolio portfolio, string symbol, decimal quantity)
        {
            // Wallet null check
            if (portfolio.Wallet == null)
                return Tuple.Create(false,
                    "Wallet not loaded. Please log in again.",
                    (Transaction)null);

            Asset asset = FindAsset(portfolio, symbol);
            if (asset == null)
                return Tuple.Create(false,
                    symbol + " was not found in the portfolio.",
                    (Transaction)null);


            decimal fee = GetFee(asset, quantity);
            decimal totalCost = (quantity * asset.CurrentPrice) + fee;

            // ENCAPSULATION: The Wallet handles its own balance check
            if (!portfolio.Wallet.HasSufficientFunds(totalCost))
                return Tuple.Create(false,
                    string.Format("Insufficient funds. Required: ${0:F2}, Available: ${1:F2}",
                        totalCost, portfolio.Wallet.Balance),
                    (Transaction)null);

            // Execute Trade
            // ENCAPSULATION: Balance is reduced via Wallet.Withdraw()
            portfolio.Wallet.Withdraw(totalCost);

            // POLYMORPHISM: asset.Buy() — Crypto or Stock handles its internal logic
            asset.Buy(quantity);

            // Create Transaction record
            var tx = new Transaction
            {
                PortfolioId = portfolio.Id,
                AssetSymbol = asset.Symbol,
                AssetType = asset.AssetType,
                Type = TransactionType.Buy,
                Quantity = quantity,
                PricePerUnit = asset.CurrentPrice,
                TotalCost = totalCost,
                FeeApplied = fee,
                Timestamp = DateTime.UtcNow,
                Notes = string.Format("{0} {1} bought @ ${2:F4}",
                    quantity, asset.Symbol, asset.CurrentPrice)
            };

            portfolio.Transactions.Add(tx);
            _transactionRepo.Add(tx);
            _portfolioRepo.Update(portfolio);
            _portfolioRepo.SaveChanges();

            string msg = string.Format(
                "Purchase successful! {0} {1} @ ${2:F4} | Total: ${3:F2} | Wallet: ${4:F2}",
                quantity, symbol, asset.CurrentPrice,
                totalCost, portfolio.Wallet.Balance);

            return Tuple.Create(true, msg, tx);
        }

        // Selling an Asset
        public Tuple<bool, string, Transaction> Sell(
            Portfolio portfolio, string symbol, decimal quantity)
        {
            Asset asset = FindAsset(portfolio, symbol);
            if (asset == null)
                return Tuple.Create(false,
                    "You do not own " + symbol,
                    (Transaction)null);

            if (quantity <= 0)
                return Tuple.Create(false, "Quantity must be positive",
                    (Transaction)null);

            // POLYMORPHISM: Check CanSell() logic
            if (!asset.CanSell(quantity))
                return Tuple.Create(false,
                    string.Format("Insufficient quantity. Owned: {0}, Requested: {1}",
                        asset.Quantity, quantity),
                    (Transaction)null);

            decimal fee = GetFee(asset, quantity);
            decimal grossProceeds = quantity * asset.CurrentPrice;
            decimal netProceeds = grossProceeds - fee;

            // POLYMORPHISM: Execute Sell logic
            asset.Sell(quantity);

            // ENCAPSULATION: Funds returned via Wallet.Deposit()
            portfolio.Wallet.Deposit(netProceeds);

            var tx = new Transaction
            {
                PortfolioId = portfolio.Id,
                AssetSymbol = asset.Symbol,
                AssetType = asset.AssetType,
                Type = TransactionType.Sell,
                Quantity = quantity,
                PricePerUnit = asset.CurrentPrice,
                TotalCost = netProceeds,
                FeeApplied = fee,
                Timestamp = DateTime.UtcNow,
                Notes = string.Format("{0} {1} sold @ ${2:F4}",
                    quantity, asset.Symbol, asset.CurrentPrice)
            };

            portfolio.Transactions.Add(tx);
            _transactionRepo.Add(tx);
            _portfolioRepo.Update(portfolio);
            _portfolioRepo.SaveChanges();

            string msg = string.Format(
                "Sale successful! {0} {1} @ ${2:F4} | Net: ${3:F2} | Wallet: ${4:F2}",
                quantity, symbol, asset.CurrentPrice,
                netProceeds, portfolio.Wallet.Balance);

            return Tuple.Create(true, msg, tx);
        }

        // Add a new asset to the portfolio
        public Tuple<bool, string> AddAsset(Portfolio portfolio, Asset asset)
        {
            bool exists = portfolio.GetAllAssets()
                .Any(a => a.Symbol == asset.Symbol);

            if (exists)
                return Tuple.Create(false,
                    asset.Symbol + " is already in the portfolio");

            asset.PortfolioId = portfolio.Id;

            if (asset is CryptoAsset)
                portfolio.CryptoAssets.Add((CryptoAsset)asset);
            else if (asset is StockAsset)
                portfolio.StockAssets.Add((StockAsset)asset);

            _portfolioRepo.Update(portfolio);
            _portfolioRepo.SaveChanges();

            return Tuple.Create(true,
                asset.AssetType + " '" + asset.Symbol + "' added successfully!");
        }

        // Find an asset by its symbol
        private Asset FindAsset(Portfolio portfolio, string symbol)
        {
            string upper = symbol.ToUpper();
            foreach (Asset a in portfolio.GetAllAssets())
            {
                if (a.Symbol == upper) return a;
            }
            return null;
        }

        // Calculate fee based on the specific asset type
        private decimal GetFee(Asset asset, decimal quantity)
        {
            if (asset is CryptoAsset)
            {
                CryptoAsset crypto = (CryptoAsset)asset;
                return crypto.GasFee +
                    (quantity * asset.CurrentPrice * crypto.NetworkFeePercent / 100);
            }
            else if (asset is StockAsset)
            {
                return ((StockAsset)asset).CommissionFee;
            }
            return 0m;
        }
    }
}