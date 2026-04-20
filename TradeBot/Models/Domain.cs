using System;
using System.Collections.Generic;

namespace TradeBot.Models
{
    // User ka account
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        public User()
        {
            Username = string.Empty;
            PasswordHash = string.Empty;
            Email = string.Empty;
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }

        // EF Core Relation
        public virtual Portfolio Portfolio { get; set; }
    }

    // User ka portfolio - YAHI CHANGE HUA HAI
    public class Portfolio
    {
        [System.ComponentModel.DataAnnotations.Key]
        [System.ComponentModel.DataAnnotations.Schema.DatabaseGenerated(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual Wallet Wallet { get; set; }
        public virtual List<Transaction> Transactions { get; set; }
        public virtual List<CryptoAsset> CryptoAssets { get; set; }
        public virtual List<StockAsset> StockAssets { get; set; }

        public Portfolio()
        {
            Name = "My Portfolio";
            CreatedAt = DateTime.UtcNow;
            Transactions = new List<Transaction>();
            CryptoAssets = new List<CryptoAsset>();
            StockAssets = new List<StockAsset>();
        }

        public List<Asset> GetAllAssets()
        {
            var all = new List<Asset>();
            all.AddRange(CryptoAssets);
            all.AddRange(StockAssets);
            return all;
        }

        public decimal GetTotalValue()
        {
            decimal assetValue = 0;
            foreach (Asset asset in GetAllAssets())
                assetValue += asset.CalculateValue();
            return assetValue + (Wallet != null ? Wallet.Balance : 0);
        }

        public override string ToString()
        {
            return string.Format("Portfolio '{0}' | Wallet: ${1:F2} | Total: ${2:F2}",
                Name,
                Wallet != null ? Wallet.Balance : 0,
                GetTotalValue());
        }
    }

    // Har buy/sell ka record
    public class Transaction
    {
        public int Id { get; set; }
        public int PortfolioId { get; set; }
        public string AssetSymbol { get; set; }
        public string AssetType { get; set; }
        public TransactionType Type { get; set; }
        public decimal Quantity { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal TotalCost { get; set; }
        public decimal FeeApplied { get; set; }
        public DateTime Timestamp { get; set; }
        public string Notes { get; set; }

        public virtual Portfolio Portfolio { get; set; }

        public Transaction()
        {
            AssetSymbol = string.Empty;
            AssetType = string.Empty;
            Notes = string.Empty;
            Timestamp = DateTime.UtcNow;
        }

        public override string ToString()
        {
            return string.Format("{0:g} | {1} {2} {3} @ ${4:F4} = ${5:F2} (Fee: ${6:F4})",
                Timestamp, Type, Quantity, AssetSymbol, PricePerUnit, TotalCost, FeeApplied);
        }
    }

    public enum TransactionType
    {
        Buy,
        Sell
    }
    // Stop Loss ya Take Profit alert
    public class PriceAlert
    {
        public int Id { get; set; }
        public int PortfolioId { get; set; }
        public string AssetSymbol { get; set; }
        public AlertType Type { get; set; }
        public decimal TargetPrice { get; set; }
        public decimal QuantityToSell { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public PriceAlert()
        {
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public override string ToString()
        {
            string typeStr = Type == AlertType.StopLoss
                ? "Stop Loss"
                : "Take Profit";

            string condition = Type == AlertType.StopLoss
                ? "neeche jaye"
                : "upar jaye";

            return string.Format(
                "[{0}] {1} — Agar {2} ${3:F2} se {4} toh {5} units sell karo",
                typeStr,
                AssetSymbol,
                AssetSymbol,
                TargetPrice,
                condition,
                QuantityToSell);
        }
    }

    // Alert ka type
    public enum AlertType
    {
        StopLoss,    // Price neeche jaye toh sell
        TakeProfit   // Price upar jaye toh sell
    }
}