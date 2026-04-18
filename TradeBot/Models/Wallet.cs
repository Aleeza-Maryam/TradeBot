using System;

namespace TradeBot.Models
{
    public class Wallet
    {
        public int Id { get; set; }
        public int PortfolioId { get; set; }  // Foreign key

        private decimal _balance;

        public decimal Balance
        {
            get { return _balance; }
            set { _balance = value; }
        }

        public string Currency { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public virtual Portfolio Portfolio { get; set; }

        public Wallet()
        {
            Currency = "USD";
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            _balance = 0m;
        }

        public Wallet(decimal initialBalance) : this()
        {
            if (initialBalance < 0)
                throw new ArgumentOutOfRangeException(
                    "initialBalance", "Balance negative nahi ho sakta");
            _balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(
                    "amount", "Deposit positive hona chahiye");
            _balance += amount;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(
                    "amount", "Withdrawal positive hona chahiye");
            if (amount > _balance)
                throw new InvalidOperationException(
                    string.Format("Paisa kam hai. Balance: ${0:F2}, Chahiye: ${1:F2}",
                        _balance, amount));
            _balance -= amount;
            UpdatedAt = DateTime.UtcNow;
        }

        public bool HasSufficientFunds(decimal amount)
        {
            return _balance >= amount;
        }

        public override string ToString()
        {
            return string.Format("Wallet [{0}] | Balance: ${1:F2}",
                Currency, _balance);
        }
    }
}