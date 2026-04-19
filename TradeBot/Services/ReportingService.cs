using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Generates CSV and JSON reports
    // Handles file writing using System.IO
    public class ReportingService
    {
        private readonly string _reportsDirectory;

        public ReportingService(string reportsDirectory = null)
        {
            _reportsDirectory = reportsDirectory
                ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reports");

            // Create the directory if it does not exist
            if (!Directory.Exists(_reportsDirectory))
                Directory.CreateDirectory(_reportsDirectory);
        }

        // Exports transaction history to a CSV file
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

            // Write file using System.IO
            File.WriteAllText(filepath, sb.ToString(), Encoding.UTF8);
            return filepath;
        }

        // Exports a portfolio snapshot to a CSV file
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

            // POLYMORPHISM: GenerateReport() is implemented differently for each asset type
            foreach (Asset asset in portfolio.GetAllAssets())
                sb.AppendLine(asset.GenerateReport());

            File.WriteAllText(filepath, sb.ToString(), Encoding.UTF8);
            return filepath;
        }

        // Exports a full report to a JSON file
        public string ExportPortfolioJson(Portfolio portfolio)
        {
            string filename = string.Format("report_{0}_{1:yyyyMMdd_HHmmss}.json",
              portfolio.Id,
              DateTime.Now);

            string filepath = Path.Combine(_reportsDirectory, filename);

            // Report data structure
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

            // JavaScriptSerializer is built-in to the .NET Framework
            var serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(reportData);

            File.WriteAllText(filepath, json, Encoding.UTF8);
            return filepath;
        }

        // Lists previously generated report files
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