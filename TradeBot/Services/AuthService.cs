using System;
using TradeBot.Interfaces;
using TradeBot.Models;

namespace TradeBot.Services
{
    // Login aur Signup yahan handle hota hai
    // Password BCrypt se hash hota hai — kabhi plain text nahi store hoga
    public class AuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IPortfolioRepository _portfolioRepo;
        private readonly Data.TradeBotDbContext _context;  // Yeh add karo

        public AuthService(
            IUserRepository userRepo,
            IPortfolioRepository portfolioRepo,
            Data.TradeBotDbContext context)  // Yeh add karo
        {
            _userRepo = userRepo;
            _portfolioRepo = portfolioRepo;
            _context = context;  // Yeh add karo
        }
        // Naya account banana
        public Tuple<bool, string, User> Signup(string username, string password, string email)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                return Tuple.Create(false, "Username 3 characters ka hona chahiye", (User)null);

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return Tuple.Create(false, "Password 6 characters ka hona chahiye", (User)null);

            if (_userRepo.UsernameExists(username))
                return Tuple.Create(false, username + " pehle se liya hua hai", (User)null);

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);

            // Step 1: User save karo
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
            // Ab user.Id DB se aa gaya

            // Step 2: Portfolio save karo
            var portfolio = new Portfolio
            {
                UserId = user.Id,
                Name = username + "'s Portfolio",
                CreatedAt = DateTime.UtcNow
            };
            _context.Portfolios.Add(portfolio);
            _context.SaveChanges();
            // Ab portfolio.Id DB se aa gaya

            // Step 3: Wallet save karo
            var wallet = new Wallet(10000m)
            {
                PortfolioId = portfolio.Id
            };
            _context.Wallets.Add(wallet);
            _context.SaveChanges();

            return Tuple.Create(true,
                "Account ban gaya! Aapke wallet mein $10,000 hain.", user);
        }
        // Login karna
        public Tuple<bool, string, User> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return Tuple.Create(false, "Username aur password zaroori hain", (User)null);

            var user = _userRepo.GetByUsername(username);
            if (user == null)
                return Tuple.Create(false, "Username ya password galat hai", (User)null);

            // BCrypt se verify karo
            bool isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!isValid)
                return Tuple.Create(false, "Username ya password galat hai", (User)null);

            return Tuple.Create(true, "Welcome back, " + username + "!", user);
        }
    }
}