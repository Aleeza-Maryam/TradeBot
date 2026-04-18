using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using TradeBot.Models;

namespace TradeBot.Services
{
    // CSV aur JSON reports generate karta hai
    // System.IO se files likhta hai
    public class ReportingService
    {
        private readonly string _reportsDirectory;

        public ReportingService(string reportsDirectory = null)
        {
            _reportsDirectory = reportsDirectory
                ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reports");

            // Folder nahi hai toh banao
            if (!Directory.Exists(_reportsDirectory))
                Directory.CreateDirectory(_reportsDirectory);
        }

        // Transaction history CSV mein export karo
        public string ExportTransactionsCsv(Portfolio portfolio)
        {
            string filename = string.Format("trades_portfolio{0}_{1:yyyyMMdd_HHmmss}.csv",
               portfolio.Id,
               DateTime.Now);

            string filepath = Path.Combine(_reportsDirectory, filename);

            var sb = new StringBuilder();

            // Header row
            sb.AppendLine(
                "Timestamp,Type,Symbol,AssetType,Quantity," +
                "PricePerUnit,TotalCost,FeeApplied,Notes");

            // Data rows
            var sorted = portfolio.Transactions
                .OrderBy(t => t.Timestamp).ToList();

            foreach (Transaction tx in sorted)
            {
                sb.AppendLine(string.Format(
                    "{0:yyyy-MM-dd HH:mm:ss},{1},{2},{3},{4},{5},{6},{7},\"{8}\"",
                    tx.Timestamp,
                    tx.Type,
                    tx.AssetSymbol,
                    tx.AssetType,
                    tx.Quantity,
                    tx.PricePerUnit,
                    tx.TotalCost,
                    tx.FeeApplied,
                    tx.Notes));
            }

            // System.IO se file likho
            File.WriteAllText(filepath, sb.ToString(), Encoding.UTF8);
            return filepath;
        }

        // Portfolio snapshot CSV mein export karo
        public string ExportPortfolioSnapshotCsv(Portfolio portfolio)
        {
            string filename = string.Format("portfolio_{0}_{1:yyyyMMdd_HHmmss}.csv",
              portfolio.Id,
              DateTime.Now);
            string filepath = Path.Combine(_reportsDirectory, filename);

            var sb = new StringBuilder();
            sb.AppendLine(
                "AssetType,Symbol,Name,Quantity," +
                "CurrentPrice,TotalValue,LastUpdated");

            // POLYMORPHISM: GenerateReport() har asset type mein alag hai
            foreach (Asset asset in portfolio.GetAllAssets())
                sb.AppendLine(asset.GenerateReport());

            File.WriteAllText(filepath, sb.ToString(), Encoding.UTF8);
            return filepath;
        }

        // Full report JSON mein export karo
        public string ExportPortfolioJson(Portfolio portfolio)
        {
            string filename = string.Format("report_{0}_{1:yyyyMMdd_HHmmss}.json",
             portfolio.Id,
             DateTime.Now);

            string filepath = Path.Combine(_reportsDirectory, filename);

            // Report ka data
            var reportData = new
            {
                GeneratedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                Username = "Portfolio_" + portfolio.Id,
                PortfolioName = portfolio.Name,
                WalletBalance = portfolio.Wallet.Balance,
                TotalPortfolioValue = portfolio.GetTotalValue(),
                Assets = portfolio.GetAllAssets().Select(a => new
                {
                    Type = a.AssetType,
                    Symbol = a.Symbol,
                    Name = a.Name,
                    Quantity = a.Quantity,
                    CurrentPrice = a.CurrentPrice,
                    TotalValue = a.CalculateValue(),
                    LastUpdated = a.LastUpdated.ToString("yyyy-MM-dd HH:mm:ss")
                }).ToList(),
                Transactions = portfolio.Transactions
                    .OrderByDescending(t => t.Timestamp)
                    .Select(t => new
                    {
                        Timestamp = t.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                        Type = t.Type.ToString(),
                        Symbol = t.AssetSymbol,
                        AssetType = t.AssetType,
                        Quantity = t.Quantity,
                        PricePerUnit = t.PricePerUnit,
                        TotalCost = t.TotalCost,
                        FeeApplied = t.FeeApplied,
                        Notes = t.Notes
                    }).ToList()
            };

            // JavaScriptSerializer .NET Framework mein built-in hai
            var serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(reportData);

            File.WriteAllText(filepath, json, Encoding.UTF8);
            return filepath;
        }

        // Pehle se bani report files ki list
        public IEnumerable<string> ListReports()
        {
            return Directory.GetFiles(_reportsDirectory, "*.*")
                .Select(Path.GetFileName);
        }

        public string ReportsDirectory
        {
            get { return _reportsDirectory; }
        }
    }
}