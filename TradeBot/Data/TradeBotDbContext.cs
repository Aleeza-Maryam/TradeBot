using System;
using System.Collections.Generic;
using System.Data.Entity;

using System.Runtime.Remoting.Contexts;
using TradeBot.Models;

namespace TradeBot.Data
{
    // EF6 ka DbContext — .NET Framework 4.7/4.8 ke liye
    public class TradeBotDbContext : DbContext
    {
        // Connection string App.config se aayegi
        public TradeBotDbContext() : base("name=TradeBotDB")
        {
        }

        // Yeh saare DB tables hain
        public DbSet<User> Users { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<CryptoAsset> CryptoAssets { get; set; }
        public DbSet<StockAsset> StockAssets { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── USER ──────────────────────────────────────────
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);
            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(150);
            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash)
                .IsRequired();

            // ── PORTFOLIO ─────────────────────────────────────
            modelBuilder.Entity<Portfolio>()
                .HasKey(p => p.Id);
            modelBuilder.Entity<Portfolio>()
                .Property(p => p.Name)
                .HasMaxLength(100);

            // One User → One Portfolio
            modelBuilder.Entity<Portfolio>()
                .HasRequired(p => p.User)
                .WithOptional(u => u.Portfolio)
                .WillCascadeOnDelete(true);

            // One Portfolio → One Wallet
            modelBuilder.Entity<Portfolio>()
                .HasRequired(p => p.Wallet)
                .WithRequiredPrincipal()
                .WillCascadeOnDelete(true);

            // One Portfolio → Many CryptoAssets
            modelBuilder.Entity<Portfolio>()
                .HasMany(p => p.CryptoAssets)
                .WithRequired()
                .HasForeignKey(c => c.PortfolioId)
                .WillCascadeOnDelete(true);

            // One Portfolio → Many StockAssets
            modelBuilder.Entity<Portfolio>()
                .HasMany(p => p.StockAssets)
                .WithRequired()
                .HasForeignKey(s => s.PortfolioId)
                .WillCascadeOnDelete(true);

            // One Portfolio → Many Transactions
            modelBuilder.Entity<Portfolio>()
                .HasMany(p => p.Transactions)
                .WithRequired(t => t.Portfolio)
                .HasForeignKey(t => t.PortfolioId)
                .WillCascadeOnDelete(true);

            // ── WALLET ────────────────────────────────────────
            modelBuilder.Entity<Wallet>()
                .HasKey(w => w.Id);
            modelBuilder.Entity<Wallet>()
                .Property(w => w.Balance)
                .HasPrecision(18, 4);
            modelBuilder.Entity<Wallet>()
                .Property(w => w.Currency)
                .HasMaxLength(10);

            // ── CRYPTO ASSET ──────────────────────────────────
            modelBuilder.Entity<CryptoAsset>()
                .HasKey(a => a.Id);
            modelBuilder.Entity<CryptoAsset>()
                .Property(a => a.Symbol)
                .IsRequired()
                .HasMaxLength(20);
            modelBuilder.Entity<CryptoAsset>()
                .Property(a => a.Name)
                .HasMaxLength(100);
            modelBuilder.Entity<CryptoAsset>()
                .Property(a => a.CurrentPrice)
                .HasPrecision(18, 8);
            modelBuilder.Entity<CryptoAsset>()
                .Property(a => a.Quantity)
                .HasPrecision(18, 8);
            modelBuilder.Entity<CryptoAsset>()
                .Property(a => a.GasFee)
                .HasPrecision(18, 8);
            modelBuilder.Entity<CryptoAsset>()
                .Property(a => a.Blockchain)
                .HasMaxLength(50);

            // ── STOCK ASSET ───────────────────────────────────
            modelBuilder.Entity<StockAsset>()
                .HasKey(a => a.Id);
            modelBuilder.Entity<StockAsset>()
                .Property(a => a.Symbol)
                .IsRequired()
                .HasMaxLength(20);
            modelBuilder.Entity<StockAsset>()
                .Property(a => a.Name)
                .HasMaxLength(100);
            modelBuilder.Entity<StockAsset>()
                .Property(a => a.CurrentPrice)
                .HasPrecision(18, 4);
            modelBuilder.Entity<StockAsset>()
                .Property(a => a.Quantity)
                .HasPrecision(18, 4);
            modelBuilder.Entity<StockAsset>()
                .Property(a => a.Exchange)
                .HasMaxLength(20);
            modelBuilder.Entity<StockAsset>()
                .Property(a => a.Sector)
                .HasMaxLength(50);

            // ── TRANSACTION ───────────────────────────────────
            modelBuilder.Entity<Transaction>()
                .HasKey(t => t.Id);
            modelBuilder.Entity<Transaction>()
                .Property(t => t.AssetSymbol)
                .IsRequired()
                .HasMaxLength(20);
            modelBuilder.Entity<Transaction>()
                .Property(t => t.AssetType)
                .HasMaxLength(20);
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Quantity)
                .HasPrecision(18, 8);
            modelBuilder.Entity<Transaction>()
                .Property(t => t.PricePerUnit)
                .HasPrecision(18, 8);
            modelBuilder.Entity<Transaction>()
                .Property(t => t.TotalCost)
                .HasPrecision(18, 4);
            modelBuilder.Entity<Transaction>()
                .Property(t => t.FeeApplied)
                .HasPrecision(18, 8);
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Notes)
                .HasMaxLength(500);
        }
    }
}