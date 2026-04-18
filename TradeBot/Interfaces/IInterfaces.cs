using System.Collections.Generic;
using TradeBot.Models;

namespace TradeBot.Interfaces
{
    // ITradable: Har tradable asset yeh implement karega
    public interface ITradable
    {
        bool CanBuy(decimal amount, decimal walletBalance);
        bool CanSell(decimal amount);
        void Buy(decimal amount);
        void Sell(decimal amount);
    }

    // IReportable: Jo bhi report mein aayega
    public interface IReportable
    {
        string GenerateReport();
    }

    // IRepository: Generic CRUD — .NET Framework mein async nahi
    public interface IRepository<T> where T : class
    {
        T GetById(int id);
        IEnumerable<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        void SaveChanges();
    }

    // IUserRepository
    public interface IUserRepository : IRepository<User>
    {
        User GetByUsername(string username);
        bool UsernameExists(string username);
    }

    // IPortfolioRepository
    public interface IPortfolioRepository : IRepository<Portfolio>
    {
        Portfolio GetByUserId(int userId);
        Portfolio GetWithAssets(int portfolioId);
    }

    // ITransactionRepository
    public interface ITransactionRepository : IRepository<Transaction>
    {
        IEnumerable<Transaction> GetByPortfolioId(int portfolioId);
        IEnumerable<Transaction> GetBySymbol(int portfolioId, string symbol);
    }
}