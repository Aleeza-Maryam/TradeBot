using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TradeBot.Interfaces
{
    // INTERFACE: ITradable
    public interface ITradable
    {
        bool CanBuy(decimal amount, decimal walletBalance);
        bool CanSell(decimal amount);
        void Buy(decimal amount);
        void Sell(decimal amount);
    }

    // INTERFACE: IReportable
    public interface IReportable
    {
        string GenerateReport();
    }

    // INTERFACE: IRepository (Generic)
    public interface IRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }

    // INTERFACE: IUserRepository
    public interface IUserRepository : IRepository<Models.User>
    {
        Task<Models.User> GetByUsernameAsync(string username);
        Task<bool> UsernameExistsAsync(string username);
    }

    // INTERFACE: IPortfolioRepository
    public interface IPortfolioRepository : IRepository<Models.Portfolio>
    {
        Task<Models.Portfolio> GetByUserIdAsync(int userId);
        Task<Models.Portfolio> GetWithAssetsAsync(int portfolioId);
    }

    // INTERFACE: ITransactionRepository
    public interface ITransactionRepository : IRepository<Models.Transaction>
    {
        Task<IEnumerable<Models.Transaction>> GetByPortfolioIdAsync(int portfolioId);
        Task<IEnumerable<Models.Transaction>> GetBySymbolAsync(int portfolioId, string symbol);
    }
}