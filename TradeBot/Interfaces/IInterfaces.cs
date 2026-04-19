using System.Collections.Generic;
using TradeBot.Models;

namespace TradeBot.Interfaces
{
    // ITradable: To be implemented by every tradable asset
    public interface ITradable
    {
        bool CanBuy(decimal amount, decimal walletBalance);
        bool CanSell(decimal amount);
        void Buy(decimal amount);
        void Sell(decimal amount);
    }

    // IReportable: For items that will be included in reports
    public interface IReportable
    {
        string GenerateReport();
    }

    // IRepository: Generic CRUD — Sync methods for .NET Framework compatibility
    public interface IRepository<T> where T : class
    {
        T GetById(int id);
        IEnumerable<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        void SaveChanges();
    }

    // IUserRepository: Handles user-specific data operations
    public interface IUserRepository : IRepository<User>
    {
        User GetByUsername(string username);
        bool UsernameExists(string username);
    }

    // IPortfolioRepository: Handles portfolio-specific data operations
    public interface IPortfolioRepository : IRepository<Portfolio>
    {
        Portfolio GetByUserId(int userId);
        Portfolio GetWithAssets(int portfolioId);
    }

    // ITransactionRepository: Handles transaction history and filtering
    public interface ITransactionRepository : IRepository<Transaction>
    {
        IEnumerable<Transaction> GetByPortfolioId(int portfolioId);
        IEnumerable<Transaction> GetBySymbol(int portfolioId, string symbol);
    }
}