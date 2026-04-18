using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeBot.Models
{
    // INHERITANCE: Asset class se inherit kar raha hai
    public class StockAsset : Asset
    {
        // Yeh properties sirf Stocks mein hoti hain
        public decimal DividendYield { get; set; }
        public decimal PriceEarningsRatio { get; set; }
        public string Exchange { get; set; }
        public string Sector { get; set; }
        public decimal CommissionFee { get; set; }
        // Yeh line add karo
        public Portfolio Portfolio { get; set; }

        public StockAsset()
        {
            Exchange = "NYSE";
            Sector = "Unknown";
            CommissionFee = 9.99m;
        }

        public override string AssetType
        {
            get { return "Stock"; }
        }

        // POLYMORPHISM: Stock ka value simple hai
        public override decimal CalculateValue()
        {
            return Quantity * CurrentPrice;
        }

        // Stock mein buy karte waqt Commission Fee lagti hai
        public override bool CanBuy(decimal amount, decimal walletBalance)
        {
            decimal totalCost = (amount * CurrentPrice) + CommissionFee;
            return amount > 0 && walletBalance >= totalCost;
        }

        // Market update mein stock ki info aati hai
        public override string GetMarketUpdate()
        {
            Random rand = new Random();
            double changeValue = rand.NextDouble() * 6 - 3;

            return string.Format("{0} ({1}): ${2:F2} ({3:+0.00;-0.00}%) | P/E: {4:F1} | Div: {5:F2}% | Sector: {6}",
                Symbol, Exchange, CurrentPrice, changeValue, PriceEarningsRatio, DividendYield, Sector);
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                string.Format(",DividendYield={0:F2}%,Exchange={1},Sector={2}", DividendYield, Exchange, Sector);
        }

        // Har saal kitna dividend milega
        public decimal GetAnnualDividendIncome()
        {
            return CalculateValue() * (DividendYield / 100);
        }

        // Commission ke saath total cost
        public decimal GetEffectiveCost(decimal amount)
        {
            return (amount * CurrentPrice) + CommissionFee;
        }
    }
}