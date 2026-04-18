using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TradeBot.Models;

namespace TradeBot.Utils
{
    // Saara display aur input/output yahan hoga
    // Business logic yahan nahi hogi — sirf UI
    public static class ConsoleUI
    {
        private static readonly string Separator = new string('=', 60);
        private static readonly string ThinLine = new string('-', 60);

        // ── DISPLAY ───────────────────────────────────────────────

        public static void PrintBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║         TradeBot v1.0                                    ║");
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

        // Portfolio ki saari info print karo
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
                Console.WriteLine("  Koi asset nahi hai. Add Asset se shuru karo.");
                Console.ResetColor();
                return;
            }

            // POLYMORPHISM: Ek loop mein saare assets print
            // Har asset ka ToString() alag hai
            Console.ForegroundColor = ConsoleColor.White;
            foreach (Asset asset in assets)
                Console.WriteLine("  " + asset.ToString());

            Console.ResetColor();
            Console.WriteLine(ThinLine);
        }

        // Transaction history print karo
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
                Console.WriteLine("  Abhi koi transaction nahi hui.");
                Console.ResetColor();
                return;
            }

            foreach (Transaction tx in txs)
            {
                // Buy green, Sell red
                Console.ForegroundColor = tx.Type == TransactionType.Buy
                    ? ConsoleColor.Green
                    : ConsoleColor.Red;
                Console.WriteLine("  " + tx.ToString());
            }

            Console.ResetColor();
        }

        // Live market prices print karo
        public static void PrintMarketUpdate(List<Asset> assets)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  LIVE MARKET  |  " + DateTime.Now.ToString("HH:mm:ss"));
            Console.ResetColor();

            // POLYMORPHISM: GetMarketUpdate() har asset type mein alag
            foreach (Asset asset in assets)
            {
                Console.ForegroundColor = asset is CryptoAsset
                    ? ConsoleColor.Magenta
                    : ConsoleColor.Blue;
                Console.WriteLine("  " + asset.GetMarketUpdate());
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  Enter dabao wapas jaane ke liye...");
            Console.ResetColor();
        }

        // ── MENUS ─────────────────────────────────────────────────

        public static string ShowMainMenu(string username)
        {
            PrintSection("MAIN MENU  |  User: " + username);
            Console.WriteLine("  [P] Portfolio Dekho");
            Console.WriteLine("  [M] Market Snapshot");
            Console.WriteLine("  [B] Asset Kharido (Buy)");
            Console.WriteLine("  [S] Asset Becho (Sell)");
            Console.WriteLine("  [A] Naya Asset Add Karo");
            Console.WriteLine("  [H] Transaction History");
            Console.WriteLine("  [R] Report Banao");
            Console.WriteLine("  [D] Paisa Daalo (Deposit)");
            Console.WriteLine("  [X] Logout");
            Console.Write("\n  Apna choice likho: ");
            string input = Console.ReadLine();
            return input != null ? input.Trim().ToUpper() : "";
        }

        public static string ShowAuthMenu()
        {
            PrintSection("TRADEBOT - LOGIN / SIGNUP");
            Console.WriteLine("  [L] Login");
            Console.WriteLine("  [S] Sign Up");
            Console.WriteLine("  [Q] Quit");
            Console.Write("\n  Apna choice likho: ");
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

        // Password likhte waqt screen pe * dikhao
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

        // Number input lo — galat hone pe dobara pucho
        public static decimal PromptDecimal(string message)
        {
            while (true)
            {
                Console.Write("  " + message + ": ");
                decimal value;
                if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
                    return value;
                PrintError("Sirf positive number likho.");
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
            Console.WriteLine(msg ?? "\n  Enter dabao aage jaane ke liye...");
            Console.ResetColor();
            Console.ReadLine();
        }

        // User se naya asset banwao step by step
        public static Asset BuildAssetInteractively()
        {
            Console.WriteLine("\n  Asset Type:");
            Console.WriteLine("    [C] Crypto  (BTC, ETH)");
            Console.WriteLine("    [S] Stock   (AAPL, MSFT)");
            Console.Write("  Type likho: ");
            string type = Console.ReadLine();
            if (type != null) type = type.Trim().ToUpper();

            if (type == "C")
            {
                CryptoAsset crypto = new CryptoAsset();
                crypto.Symbol = Prompt("Symbol (maslan BTC)");
                crypto.Name = Prompt("Pura naam (maslan Bitcoin)");
                crypto.CurrentPrice = PromptDecimal("Abhi ki price (USD)");
                crypto.GasFee = PromptDecimal("Gas fee per trade (USD)");
                crypto.NetworkFeePercent = PromptDecimal("Network fee % (maslan 0.1)");
                crypto.Blockchain = Prompt("Blockchain (maslan Ethereum)");
                string defi = Prompt("DeFi hai? (y/n)");
                crypto.IsDefi = defi.ToLower() == "y";
                crypto.Quantity = 0;
                return crypto;
            }
            else if (type == "S")
            {
                StockAsset stock = new StockAsset();
                stock.Symbol = Prompt("Symbol (maslan AAPL)");
                stock.Name = Prompt("Company ka naam");
                stock.CurrentPrice = PromptDecimal("Abhi ki price (USD)");
                stock.Exchange = Prompt("Exchange (NYSE / NASDAQ)");
                stock.Sector = Prompt("Sector (maslan Technology)");
                stock.DividendYield = PromptDecimal("Dividend yield % (0 agar nahi)");
                stock.PriceEarningsRatio = PromptDecimal("P/E Ratio");
                stock.CommissionFee = PromptDecimal("Broker commission per trade (USD)");
                stock.Quantity = 0;
                return stock;
            }

            PrintError("Galat type. C ya S likho.");
            return null;
        }
    }
}