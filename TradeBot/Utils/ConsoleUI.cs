using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TradeBot.Models;
using TradeBot.Services;

namespace TradeBot.Utils
{
    // All display and input/output logic is handled here
    // Business logic is excluded — this class serves only as the UI layer
    public static class ConsoleUI
    {
        private static readonly string Separator = new string('=', 60);
        private static readonly string ThinLine = new string('-', 60);

        // ── DISPLAY ───────────────────────────────────────────────

        public static void PrintBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           TradeBot v1.0                                  ║");
            Console.WriteLine("║    Console Portfolio Simulator  |  C# .NET Framework     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void PrintSection(string title)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n" + Separator);
            Console.WriteLine("  " + title);
            Console.WriteLine(Separator);
            Console.ResetColor();
        }

        // Prints all portfolio information
        public static void PrintPortfolio(Portfolio portfolio)
        {
            PrintSection("PORTFOLIO OVERVIEW");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  " + portfolio.ToString());
            Console.ResetColor();

            Console.WriteLine(ThinLine);

            List<Asset> assets = portfolio.GetAllAssets();

            if (assets.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  No assets found. Start by using 'Add Asset'.");
                Console.ResetColor();
                return;
            }

            // POLYMORPHISM: Iterates through all assets in a single loop
            // Each asset uses its specific ToString() implementation
            Console.ForegroundColor = ConsoleColor.White;
            foreach (Asset asset in assets)
                Console.WriteLine("  " + asset.ToString());

            Console.ResetColor();
            Console.WriteLine(ThinLine);
        }

        // Prints transaction history
        public static void PrintTransactionHistory(Portfolio portfolio, int limit = 10)
        {
            PrintSection("TRANSACTION HISTORY");

            List<Transaction> txs = portfolio.Transactions
                .OrderByDescending(t => t.Timestamp)
                .Take(limit)
                .ToList();

            if (txs.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  No transactions have been recorded yet.");
                Console.ResetColor();
                return;
            }

            foreach (Transaction tx in txs)
            {
                // Buy entries are green, Sell entries are red
                Console.ForegroundColor = tx.Type == TransactionType.Buy
                    ? ConsoleColor.Green
                    : ConsoleColor.Red;
                Console.WriteLine("  " + tx.ToString());
            }

            Console.ResetColor();
        }

        // Prints live market price updates
        public static void PrintMarketUpdate(List<Asset> assets)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  LIVE MARKET  |  " + DateTime.Now.ToString("HH:mm:ss"));
            Console.ResetColor();

            // POLYMORPHISM: GetMarketUpdate() varies by asset type
            foreach (Asset asset in assets)
            {
                Console.ForegroundColor = asset is CryptoAsset
                    ? ConsoleColor.Magenta
                    : ConsoleColor.Blue;
                Console.WriteLine("  " + asset.GetMarketUpdate());
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  Press Enter to go back...");
            Console.ResetColor();
        }

        // ── MENUS ─────────────────────────────────────────────────

        public static string ShowMainMenu(string username)
        {
            PrintSection("MAIN MENU  |  User: " + username);
            Console.WriteLine("  [P] View Portfolio");
            Console.WriteLine("  [AN] Portfolio Analytics");
            Console.WriteLine("  [M] Market Snapshot");
            Console.WriteLine("  [B] Buy Asset");
            Console.WriteLine("  [S] Sell Asset");
            Console.WriteLine("  [A] Add New Asset");
            Console.WriteLine("  [H] Transaction History");
            Console.WriteLine("  [R] Generate Report");
            Console.WriteLine("  [D] Deposit Funds");
            Console.WriteLine("  [X] Logout");
            Console.Write("\n  Enter your choice: ");
            string input = Console.ReadLine();
            return input != null ? input.Trim().ToUpper() : "";
        }

        public static string ShowAuthMenu()
        {
            PrintSection("TRADEBOT - LOGIN / SIGNUP");
            Console.WriteLine("  [L] Login");
            Console.WriteLine("  [S] Sign Up");
            Console.WriteLine("  [Q] Quit");
            Console.Write("\n  Enter your choice: ");
            string input = Console.ReadLine();
            return input != null ? input.Trim().ToUpper() : "";
        }

        // ── INPUT HELPERS ─────────────────────────────────────────

        public static string Prompt(string message)
        {
            Console.Write("  " + message + ": ");
            string input = Console.ReadLine();
            return input != null ? input.Trim() : "";
        }

        // Mask password input with asterisks on the screen
        public static string PromptPassword(string message)
        {
            Console.Write("  " + message + ": ");
            StringBuilder password = new StringBuilder();
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b");
                }
            }
            while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password.ToString();
        }

        // Captures decimal input — re-prompts if input is invalid
        public static decimal PromptDecimal(string message)
        {
            while (true)
            {
                Console.Write("  " + message + ": ");
                decimal value;
                if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
                    return value;
                PrintError("Please enter a positive numeric value.");
            }
        }

        // ── MESSAGES ──────────────────────────────────────────────

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n  >> " + message);
            Console.ResetColor();
            Pause();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n  !! " + message);
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  -- " + message);
            Console.ResetColor();
        }

        public static void Pause(string msg = null)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(msg ?? "\n  Press Enter to continue...");
            Console.ResetColor();
            Console.ReadLine();
        }

        // Interactively builds a new asset step by step
        public static Asset BuildAssetInteractively()
        {
            Console.WriteLine("\n  Asset Type:");
            Console.WriteLine("    [C] Crypto  (e.g., BTC, ETH)");
            Console.WriteLine("    [S] Stock   (e.g., AAPL, MSFT)");
            Console.Write("  Select type: ");
            string type = Console.ReadLine();
            if (type != null) type = type.Trim().ToUpper();

            if (type == "C")
            {
                CryptoAsset crypto = new CryptoAsset();
                crypto.Symbol = Prompt("Symbol (e.g., BTC)");
                crypto.Name = Prompt("Full Name (e.g., Bitcoin)");
                crypto.CurrentPrice = PromptDecimal("Current Price (USD)");
                crypto.GasFee = PromptDecimal("Gas fee per trade (USD)");
                crypto.NetworkFeePercent = PromptDecimal("Network fee % (e.g., 0.1)");
                crypto.Blockchain = Prompt("Blockchain (e.g., Ethereum)");
                string defi = Prompt("Is it DeFi? (y/n)");
                crypto.IsDefi = defi.ToLower() == "y";
                crypto.Quantity = 0;
                return crypto;
            }
            else if (type == "S")
            {
                StockAsset stock = new StockAsset();
                stock.Symbol = Prompt("Symbol (e.g., AAPL)");
                stock.Name = Prompt("Company Name");
                stock.CurrentPrice = PromptDecimal("Current Price (USD)");
                stock.Exchange = Prompt("Exchange (e.g., NYSE / NASDAQ)");
                stock.Sector = Prompt("Sector (e.g., Technology)");
                stock.DividendYield = PromptDecimal("Dividend yield % (enter 0 if none)");
                stock.PriceEarningsRatio = PromptDecimal("P/E Ratio");
                stock.CommissionFee = PromptDecimal("Broker commission per trade (USD)");
                stock.Quantity = 0;
                return stock;
            }

            PrintError("Invalid type. Please select C or S.");
            return null;
        }
        
        public static void PrintAnalytics(PortfolioAnalytics analytics)
        {
            PrintSection("PORTFOLIO ANALYTICS");

            if (analytics.AssetAnalytics.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  Koi asset nahi hai ya abhi tak koi trade nahi hui.");
                Console.ResetColor();
                Pause();
                return;
            }

            // ── OVERALL SUMMARY ───────────────────────────────────
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  OVERALL SUMMARY");
            Console.WriteLine("  " + new string('-', 50));

            // Total Invested
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Total Invested:      ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(string.Format("${0:F2}", analytics.TotalInvested));

            // Current Value
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Current Value:       ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(string.Format("${0:F2}", analytics.TotalCurrentValue));

            // Total Profit Loss
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Total Profit/Loss:   ");

            // Green agar profit, Red agar loss
            if (analytics.TotalProfitLoss >= 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(string.Format("+${0:F2} (+{1:F2}%)",
                    analytics.TotalProfitLoss,
                    analytics.TotalProfitLossPercent));
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(string.Format("-${0:F2} ({1:F2}%)",
                    Math.Abs(analytics.TotalProfitLoss),
                    analytics.TotalProfitLossPercent));
            }

            // ── ASSET WISE BREAKDOWN ──────────────────────────────
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n  ASSET WISE BREAKDOWN");
            Console.WriteLine("  " + new string('-', 50));

            foreach (var asset in analytics.AssetAnalytics)
            {
                // Asset naam
                Console.ForegroundColor = asset.AssetType == "Crypto"
                    ? ConsoleColor.Magenta
                    : ConsoleColor.Blue;
                Console.WriteLine(string.Format("\n  [{0}] {1}",
                    asset.AssetType, asset.Symbol));

                // Invested
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("    Invested:    ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(string.Format("${0:F2}", asset.InvestedAmount));

                // Current Value
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("    Current:     ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(string.Format("${0:F2}", asset.CurrentValue));

                // Profit Loss
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("    P/L:         ");

                if (asset.ProfitLoss >= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(string.Format("+${0:F2} (+{1:F2}%) >>",
                        asset.ProfitLoss,
                        asset.ProfitLossPercent));
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(string.Format("-${0:F2} ({1:F2}%) <<",
                        Math.Abs(asset.ProfitLoss),
                        asset.ProfitLossPercent));
                }
            }

            // ── BEST AND WORST ────────────────────────────────────
            Console.WriteLine("\n  " + new string('-', 50));

            if (analytics.BestPerformer != null)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  BEST PERFORMER:   ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(string.Format("{0}  +{1:F2}%  >>",
                    analytics.BestPerformer.Symbol,
                    analytics.BestPerformer.ProfitLossPercent));
            }

            if (analytics.WorstPerformer != null)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  WORST PERFORMER:  ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(string.Format("{0}   {1:F2}%  <<",
                    analytics.WorstPerformer.Symbol,
                    analytics.WorstPerformer.ProfitLossPercent));
            }

            Console.ResetColor();
            Console.WriteLine();
            Pause();
        }
    }
}