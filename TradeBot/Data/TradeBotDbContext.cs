using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using TradeBot.Models;

namespace TradeBot.Data
{
    public class TradeBotDbContext : DbContext
    {
        public TradeBotDbContext() : base("name=TradeBotDB")
        {
            // COMPLETELY DISABLE MIGRATIONS
            Database.SetInitializer<TradeBotDbContext>(new CreateDatabaseIfNotExists<TradeBotDbContext>());
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<CryptoAsset> CryptoAssets { get; set; }
        public DbSet<StockAsset> StockAssets { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── USER CONFIGURATION ──────────────────────────────────
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);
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

            // ── PORTFOLIO CONFIGURATION ─────────────────────────────
            modelBuilder.Entity<Portfolio>()
                .HasKey(p => p.Id);
            modelBuilder.Entity<Portfolio>()
                .Property(p => p.Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<Portfolio>()
                .Property(p => p.Name)
                .HasMaxLength(100);
            modelBuilder.Entity<Portfolio>()
                .Property(p => p.UserId)
                .IsRequired();

            // ── WALLET CONFIGURATION ────────────────────────────────
            modelBuilder.Entity<Wallet>()
                .HasKey(w => w.Id);
            modelBuilder.Entity<Wallet>()
                .Property(w => w.Balance)
                .HasPrecision(18, 4);
            modelBuilder.Entity<Wallet>()
                .Property(w => w.Currency)
                .HasMaxLength(10);
            modelBuilder.Entity<Wallet>()
                .HasRequired(w => w.Portfolio)
                .WithMany()
                .HasForeignKey(w => w.PortfolioId)
                .WillCascadeOnDelete(false);

            // ── CRYPTO ASSET CONFIGURATION ──────────────────────────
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
            modelBuilder.Entity<CryptoAsset>()
                .HasRequired(c => c.Portfolio)
                .WithMany(p => p.CryptoAssets)
                .HasForeignKey(c => c.PortfolioId)
                .WillCascadeOnDelete(true);

            // ── STOCK ASSET CONFIGURATION ───────────────────────────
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
            modelBuilder.Entity<StockAsset>()
                .HasRequired(s => s.Portfolio)
                .WithMany(p => p.StockAssets)
                .HasForeignKey(s => s.PortfolioId)
                .WillCascadeOnDelete(true);

            // ── TRANSACTION CONFIGURATION ───────────────────────────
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
            modelBuilder.Entity<Transaction>()
                .HasRequired(t => t.Portfolio)
                .WithMany(p => p.Transactions)
                .HasForeignKey(t => t.PortfolioId)
                .WillCascadeOnDelete(true);
        }
    }
}