using System;
using System.Linq;
using TradeBot.Interfaces;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Buy aur Sell yahan execute hote hain
    // Balance check, fees calculate, DB update — sab yahan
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

        // Asset khareedna
        public Tuple<bool, string, Transaction> Buy(
            Portfolio portfolio, string symbol, decimal quantity)
        {
            // Asset dhundho
            Asset asset = FindAsset(portfolio, symbol);
            if (asset == null)
                return Tuple.Create(false,
                    symbol + " portfolio mein nahi mila. Pehle Add karo.",
                    (Transaction)null);

            if (quantity <= 0)
                return Tuple.Create(false, "Quantity positive honi chahiye",
                    (Transaction)null);

            // Fee calculate karo
            decimal fee = GetFee(asset, quantity);
            decimal totalCost = (quantity * asset.CurrentPrice) + fee;

            // ENCAPSULATION: Wallet khud check karta hai balance
            if (!portfolio.Wallet.HasSufficientFunds(totalCost))
                return Tuple.Create(false,
                    string.Format("Paisa kam hai. Chahiye: ${0:F2}, Hai: ${1:F2}",
                        totalCost, portfolio.Wallet.Balance),
                    (Transaction)null);

            // Trade execute karo
            // ENCAPSULATION: Wallet.Withdraw() se balance ghata
            portfolio.Wallet.Withdraw(totalCost);

            // POLYMORPHISM: asset.Buy() — Crypto ya Stock apna kaam khud karta hai
            asset.Buy(quantity);

            // Transaction record banao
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
                "Khareed liya! {0} {1} @ ${2:F4} | Total: ${3:F2} | Wallet: ${4:F2}",
                quantity, symbol, asset.CurrentPrice,
                totalCost, portfolio.Wallet.Balance);

            return Tuple.Create(true, msg, tx);
        }

        // Asset bechna
        public Tuple<bool, string, Transaction> Sell(
            Portfolio portfolio, string symbol, decimal quantity)
        {
            Asset asset = FindAsset(portfolio, symbol);
            if (asset == null)
                return Tuple.Create(false,
                    "Aapke paas " + symbol + " nahi hai",
                    (Transaction)null);

            if (quantity <= 0)
                return Tuple.Create(false, "Quantity positive honi chahiye",
                    (Transaction)null);

            // POLYMORPHISM: CanSell() check karo
            if (!asset.CanSell(quantity))
                return Tuple.Create(false,
                    string.Format("Itni quantity nahi. Hai: {0}, Manga: {1}",
                        asset.Quantity, quantity),
                    (Transaction)null);

            decimal fee = GetFee(asset, quantity);
            decimal grossProceeds = quantity * asset.CurrentPrice;
            decimal netProceeds = grossProceeds - fee;

            // POLYMORPHISM: Sell execute
            asset.Sell(quantity);

            // ENCAPSULATION: Wallet.Deposit() se paisa wapas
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
                "Bech diya! {0} {1} @ ${2:F4} | Net: ${3:F2} | Wallet: ${4:F2}",
                quantity, symbol, asset.CurrentPrice,
                netProceeds, portfolio.Wallet.Balance);

            return Tuple.Create(true, msg, tx);
        }

        // Naya asset portfolio mein add karo
        public Tuple<bool, string> AddAsset(Portfolio portfolio, Asset asset)
        {
            bool exists = portfolio.GetAllAssets()
                .Any(a => a.Symbol == asset.Symbol);

            if (exists)
                return Tuple.Create(false,
                    asset.Symbol + " pehle se portfolio mein hai");

            asset.PortfolioId = portfolio.Id;

            if (asset is CryptoAsset)
                portfolio.CryptoAssets.Add((CryptoAsset)asset);
            else if (asset is StockAsset)
                portfolio.StockAssets.Add((StockAsset)asset);

            _portfolioRepo.Update(portfolio);
            _portfolioRepo.SaveChanges();

            return Tuple.Create(true,
                asset.AssetType + " '" + asset.Symbol + "' add ho gaya!");
        }

        // Symbol se asset dhundho
        private Asset FindAsset(Portfolio portfolio, string symbol)
        {
            string upper = symbol.ToUpper();
            foreach (Asset a in portfolio.GetAllAssets())
            {
                if (a.Symbol == upper) return a;
            }
            return null;
        }

        // Fee calculate karo asset type ke hisaab se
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