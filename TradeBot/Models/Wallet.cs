using System;

namespace TradeBot.Models
{
    // ENCAPSULATION: Balance ko protect kiya gaya hai
    // Koi bhi directly balance change nahi kar sakta
    // Sirf Deposit() aur Withdraw() se hoga
    public class Wallet
    {
        // Private field — bahar se direct access nahi
        private decimal _balance;

        public int Id { get; set; }
        public int UserId { get; set; }
        public string Currency { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Sirf read kar sakte hain, set private hai
        public decimal Balance
        {
            get { return _balance; }
            private set { _balance = value; }
        }

        // Jab naya wallet banao toh starting balance do
        public Wallet(decimal initialBalance = 10000)
        {
            if (initialBalance < 0)
                throw new ArgumentOutOfRangeException(nameof(initialBalance), "Balance negative nahi ho sakta");

            _balance = initialBalance;
            Currency = "USD";
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        // EF Core ke liye zaroori hai yeh empty constructor
        public Wallet()
        {
            Currency = "USD";
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        // Paise daalne ke liye
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit positive hona chahiye");

            _balance += amount;
            UpdatedAt = DateTime.UtcNow;
        }

        // Paise nikalne ke liye
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal positive hona chahiye");

            if (amount > _balance)
            {
                throw new InvalidOperationException(
                    string.Format("Paisa kam hai. Balance: {0:F2}, Chahiye: {1:F2}", _balance, amount));
            }

            _balance -= amount;
            UpdatedAt = DateTime.UtcNow;
        }

        // Check karo bina balance change kiye
        public bool HasSufficientFunds(decimal amount)
        {
            return _balance >= amount;
        }

        public override string ToString()
        {
            return string.Format("Wallet [{0}] | Balance: ${1:F2}", Currency, _balance);
        }
    }
}