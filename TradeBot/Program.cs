using System;
using System.Collections.Generic;
using TradeBot.Data;
using TradeBot.Models;
using TradeBot.Repositories;
using TradeBot.Services;
using TradeBot.Utils;

namespace TradeBot
{
    class Program
    {
        static void Main(string[] args)
        {
            // ── DB aur Services setup ─────────────────────────────
            TradeBotDbContext context = new TradeBotDbContext();

            // Repository Pattern: Services directly DB se baat nahi karte
            UserRepository userRepo = new UserRepository(context);
            PortfolioRepository portfolioRepo = new PortfolioRepository(context);
            TransactionRepository transactionRepo = new TransactionRepository(context);

            AuthService authService = new AuthService(userRepo, portfolioRepo, context);
            TradingEngine tradingEngine = new TradingEngine(portfolioRepo, transactionRepo);
            MarketSimulator simulator = new MarketSimulator();
            ReportingService reporter = new ReportingService();

            // Banner print karo
            ConsoleUI.PrintBanner();
            ConsoleUI.PrintInfo("Database se connect ho raha hai...");

            // DB migrate karo — pehli baar tables banenge
            context.Database.CreateIfNotExists();
            ConsoleUI.PrintSuccess("Database ready hai!");

            // ── AUTH LOOP ─────────────────────────────────────────
            User currentUser = null;
            Portfolio portfolio = null;

            while (currentUser == null)
            {
                string authChoice = ConsoleUI.ShowAuthMenu();

                if (authChoice == "Q")
                {
                    Console.WriteLine("  Khuda Hafiz!");
                    return;
                }
                else if (authChoice == "L")
                {
                    string username = ConsoleUI.Prompt("Username");
                    string password = ConsoleUI.PromptPassword("Password");

                    Tuple<bool, string, User> result =
                        authService.Login(username, password);

                    if (result.Item1)
                    {
                        currentUser = result.Item3;
                        portfolio = portfolioRepo.GetByUserId(currentUser.Id);
                        ConsoleUI.PrintSuccess(result.Item2);
                    }
                    else
                    {
                        ConsoleUI.PrintError(result.Item2);
                    }
                }
                else if (authChoice == "S")
                {
                    string username = ConsoleUI.Prompt("Username");
                    string email = ConsoleUI.Prompt("Email");
                    string password = ConsoleUI.PromptPassword("Password");

                    Tuple<bool, string, User> result =
                        authService.Signup(username, password, email);

                    if (result.Item1)
                    {
                        currentUser = result.Item3;
                        portfolio = portfolioRepo.GetByUserId(currentUser.Id);
                        ConsoleUI.PrintSuccess(result.Item2);
                    }
                    else
                    {
                        ConsoleUI.PrintError(result.Item2);
                    }
                }
            }

            if (portfolio == null)
            {
                ConsoleUI.PrintError("Portfolio nahi mila. App band ho rahi hai.");
                return;
            }

            

            // ── Default Assets — Pehli baar ke liye ─────────────
            if (portfolio.GetAllAssets().Count == 0)
            {
                tradingEngine.AddAsset(portfolio, new CryptoAsset
                {
                    Symbol = "BTC",
                    Name = "Bitcoin",
                    CurrentPrice = 67420.50m,
                    GasFee = 2.50m,
                    NetworkFeePercent = 0.1m,
                    Blockchain = "Bitcoin",
                    IsDefi = false,
                    Quantity = 0
                });

                tradingEngine.AddAsset(portfolio, new CryptoAsset
                {
                    Symbol = "ETH",
                    Name = "Ethereum",
                    CurrentPrice = 3512.80m,
                    GasFee = 1.20m,
                    NetworkFeePercent = 0.15m,
                    Blockchain = "Ethereum",
                    IsDefi = true,
                    Quantity = 0
                });

                tradingEngine.AddAsset(portfolio, new StockAsset
                {
                    Symbol = "AAPL",
                    Name = "Apple Inc.",
                    CurrentPrice = 189.30m,
                    Exchange = "NASDAQ",
                    Sector = "Technology",
                    DividendYield = 0.5m,
                    PriceEarningsRatio = 28.5m,
                    CommissionFee = 9.99m,
                    Quantity = 0
                });

                tradingEngine.AddAsset(portfolio, new StockAsset
                {
                    Symbol = "MSFT",
                    Name = "Microsoft Corporation",
                    CurrentPrice = 378.85m,
                    Exchange = "NASDAQ",
                    Sector = "Technology",
                    DividendYield = 0.7m,
                    PriceEarningsRatio = 32.1m,
                    CommissionFee = 9.99m,
                    Quantity = 0
                });

                // Fresh portfolio load karo DB se
                portfolio = portfolioRepo.GetByUserId(currentUser.Id);
                
                ConsoleUI.PrintInfo("Default assets load ho gaye: BTC, ETH, AAPL, MSFT");
            }

            // Market simulation start karo
            simulator.Start(portfolio);
            ConsoleUI.PrintInfo("Market simulation shuru ho gayi! Har 5 second mein prices update hongi.");

            // ── MAIN APP LOOP ─────────────────────────────────────
            bool running = true;

            while (running)
            {
                string choice = ConsoleUI.ShowMainMenu(currentUser.Username);

                // Har action se pehle fresh data lo DB se
                Portfolio freshPortfolio =
                    portfolioRepo.GetWithAssets(portfolio.Id) ?? portfolio;
                

                switch (choice)
                {
                    case "P":
                        ConsoleUI.PrintPortfolio(freshPortfolio);
                        ConsoleUI.Pause();
                        break;

                    case "M":
                        ConsoleUI.PrintMarketUpdate(freshPortfolio.GetAllAssets());
                        Console.ReadLine();
                        break;

                    case "B":
                        ConsoleUI.PrintSection("ASSET KHARIDO");
                        string buySymbol = ConsoleUI.Prompt("Symbol (maslan BTC)").ToUpper();
                        decimal buyQty = ConsoleUI.PromptDecimal("Kitni quantity");

                        Tuple<bool, string, Transaction> buyResult =
                            tradingEngine.Buy(freshPortfolio, buySymbol, buyQty);

                        if (buyResult.Item1)
                            ConsoleUI.PrintSuccess(buyResult.Item2);
                        else
                        {
                            ConsoleUI.PrintError(buyResult.Item2);
                            ConsoleUI.Pause();
                        }
                        break;

                    case "S":
                        ConsoleUI.PrintSection("ASSET BECHO");
                        string sellSymbol = ConsoleUI.Prompt("Symbol (maslan BTC)").ToUpper();
                        decimal sellQty = ConsoleUI.PromptDecimal("Kitni quantity");

                        Tuple<bool, string, Transaction> sellResult =
                            tradingEngine.Sell(freshPortfolio, sellSymbol, sellQty);

                        if (sellResult.Item1)
                            ConsoleUI.PrintSuccess(sellResult.Item2);
                        else
                        {
                            ConsoleUI.PrintError(sellResult.Item2);
                            ConsoleUI.Pause();
                        }
                        break;

                    case "A":
                        ConsoleUI.PrintSection("NAYA ASSET ADD KARO");
                        Asset newAsset = ConsoleUI.BuildAssetInteractively();
                        if (newAsset != null)
                        {
                            Tuple<bool, string> addResult =
                                tradingEngine.AddAsset(freshPortfolio, newAsset);

                            if (addResult.Item1)
                                ConsoleUI.PrintSuccess(addResult.Item2);
                            else
                                ConsoleUI.PrintError(addResult.Item2);
                        }
                        break;

                    case "H":
                        ConsoleUI.PrintTransactionHistory(freshPortfolio);
                        ConsoleUI.Pause();
                        break;

                    case "R":
                        ConsoleUI.PrintSection("REPORT BANAO");
                        Console.WriteLine("  [1] Transaction history (CSV)");
                        Console.WriteLine("  [2] Portfolio snapshot (CSV)");
                        Console.WriteLine("  [3] Full report (JSON)");
                        Console.Write("  Choice: ");
                        string rChoice = Console.ReadLine();

                        string reportPath = null;

                        if (rChoice == "1")
                            reportPath = reporter.ExportTransactionsCsv(freshPortfolio);
                        else if (rChoice == "2")
                            reportPath = reporter.ExportPortfolioSnapshotCsv(freshPortfolio);
                        else if (rChoice == "3")
                            reportPath = reporter.ExportPortfolioJson(freshPortfolio);

                        if (reportPath != null)
                            ConsoleUI.PrintSuccess("Report save ho gayi: " + reportPath);
                        else
                            ConsoleUI.PrintError("Galat choice.");
                        break;

                    case "D":
                        ConsoleUI.PrintSection("PAISA DAALO");
                        decimal depositAmt = ConsoleUI.PromptDecimal("Kitna daalna hai (USD)");
                        freshPortfolio.Wallet.Deposit(depositAmt);
                        portfolioRepo.Update(freshPortfolio);
                        portfolioRepo.SaveChanges();
                        ConsoleUI.PrintSuccess(string.Format(
                            "${0:F2} add ho gaye. Naya balance: ${1:F2}",
                            depositAmt, freshPortfolio.Wallet.Balance));
                        break;

                    case "X":
                        simulator.Stop();
                        ConsoleUI.PrintInfo("Logout ho gaye. Khuda Hafiz, " + currentUser.Username + "!");
                        running = false;
                        break;

                    default:
                        ConsoleUI.PrintError("Galat option. Dobara try karo.");
                        break;
                }
            }

            // Context dispose karo
            context.Dispose();
        }
    }
}