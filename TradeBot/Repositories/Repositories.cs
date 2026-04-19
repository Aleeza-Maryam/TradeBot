using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using TradeBot.Data;
using TradeBot.Interfaces;
using TradeBot.Models;

namespace TradeBot.Repositories
{
    // REPOSITORY PATTERN: EF6 ka data access yahan hoga
    // Services directly DB se baat nahi karenge
    // Sirf Repository ke through jayenge

    // ── BASE REPOSITORY ───────────────────────────────────────────
    // Generic class — saare basic CRUD operations yahan hain
    // T koi bhi class ho sakti hai
    public abstract class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly TradeBotDbContext _context;
        protected readonly DbSet<T> _dbSet;

        protected BaseRepository(TradeBotDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public virtual void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public virtual void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
        }

        public virtual void Delete(int id)
        {
            T entity = _dbSet.Find(id);
            if (entity != null)
                _dbSet.Remove(entity);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }

    // ── USER REPOSITORY ───────────────────────────────────────────
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(TradeBotDbContext context) : base(context)
        {
        }

        // Add override — entity attach karke save karo
        public override void Add(User entity)
        {
            _context.Users.Add(entity);
        }

        public User GetByUsername(string username)
        {
            return _context.Users
                .FirstOrDefault(u => u.Username == username && u.IsActive);
        }

        public bool UsernameExists(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }
    }

    // ── PORTFOLIO REPOSITORY ──────────────────────────────────────
    public class PortfolioRepository : BaseRepository<Portfolio>, IPortfolioRepository
    {
        public PortfolioRepository(TradeBotDbContext context) : base(context)
        {
        }

        public Portfolio GetByUserId(int userId)
        {
            var portfolio = _context.Portfolios
                .Include(p => p.CryptoAssets)
                .Include(p => p.StockAssets)
                .Include(p => p.Transactions)
                .FirstOrDefault(p => p.UserId == userId);

            if (portfolio != null)
            {
                // Wallet alag se load karo
                portfolio.Wallet = _context.Wallets
                    .FirstOrDefault(w => w.PortfolioId == portfolio.Id);
            }

            return portfolio;
        }

        public Portfolio GetWithAssets(int portfolioId)
        {
            var portfolio = _context.Portfolios
                .Include(p => p.CryptoAssets)
                .Include(p => p.StockAssets)
                .Include(p => p.Transactions)
                .FirstOrDefault(p => p.Id == portfolioId);

            if (portfolio != null)
            {
                // Wallet alag se load karo
                portfolio.Wallet = _context.Wallets
                    .FirstOrDefault(w => w.PortfolioId == portfolio.Id);
            }

            return portfolio;
        }
    }

    // ── TRANSACTION REPOSITORY ────────────────────────────────────
    public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(TradeBotDbContext context) : base(context)
        {
        }

        // Portfolio ki poori history — latest pehle
        public IEnumerable<Transaction> GetByPortfolioId(int portfolioId)
        {
            return _context.Transactions
                .Where(t => t.PortfolioId == portfolioId)
                .OrderByDescending(t => t.Timestamp)
                .ToList();
        }

        // Kisi ek asset ki history — jaise sirf BTC
        public IEnumerable<Transaction> GetBySymbol(int portfolioId, string symbol)
        {
            return _context.Transactions
                .Where(t => t.PortfolioId == portfolioId
                         && t.AssetSymbol == symbol.ToUpper())
                .OrderByDescending(t => t.Timestamp)
                .ToList();
        }
    }
}