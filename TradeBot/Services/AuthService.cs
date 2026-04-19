using System;
using TradeBot.Interfaces;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Login and Signup are handled here
    // Passwords are hashed using BCrypt — they are never stored as plain text
    public class AuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IPortfolioRepository _portfolioRepo;
        private readonly Data.TradeBotDbContext _context;

        public AuthService(
            IUserRepository userRepo,
            IPortfolioRepository portfolioRepo,
            Data.TradeBotDbContext context)
        {
            _userRepo = userRepo;
            _portfolioRepo = portfolioRepo;
            _context = context;
        }

        // Creates a new account
        public Tuple<bool, string, User> Signup(string username, string password, string email)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                return Tuple.Create(false, "Username must be at least 3 characters long", (User)null);

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return Tuple.Create(false, "Password must be at least 6 characters long", (User)null);

            if (_userRepo.UsernameExists(username))
                return Tuple.Create(false, "Username '" + username + "' is already taken", (User)null);

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);

            // Step 1: Save the User
            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = hashedPassword,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            // user.Id is now populated by the database

            // Step 2: Save the Portfolio
            var portfolio = new Portfolio
            {
                UserId = user.Id,
                Name = username + "'s Portfolio",
                CreatedAt = DateTime.UtcNow
            };
            _context.Portfolios.Add(portfolio);
            _context.SaveChanges();
            // portfolio.Id is now populated by the database

            // Step 3: Save the Wallet
            var wallet = new Wallet(10000m)
            {
                PortfolioId = portfolio.Id
            };
            _context.Wallets.Add(wallet);
            _context.SaveChanges();

            return Tuple.Create(true,
                "Account created successfully! Your wallet has been credited with $10,000.", user);
        }

        // Handles user login
        public Tuple<bool, string, User> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return Tuple.Create(false, "Username and password are required", (User)null);

            var user = _userRepo.GetByUsername(username);
            if (user == null)
                return Tuple.Create(false, "Invalid username or password", (User)null);

            // Verify using BCrypt
            bool isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!isValid)
                return Tuple.Create(false, "Invalid username or password", (User)null);

            return Tuple.Create(true, "Welcome back, " + username + "!", user);
        }
    }
}