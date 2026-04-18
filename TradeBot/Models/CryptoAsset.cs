using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeBot.Models
{
    // INHERITANCE: Asset class se inherit kar raha hai
    public class CryptoAsset : Asset
    {
        // Yeh properties sirf Crypto mein hoti hain
        public decimal GasFee { get; set; }
        public decimal NetworkFeePercent { get; set; }
        public string Blockchain { get; set; }
        public bool IsDefi { get; set; }
        public Portfolio Portfolio { get; set; }
        public CryptoAsset()
        {
            Blockchain = "Unknown";
        }

        public override string AssetType
        {
            get { return "Crypto"; }
        }

        // POLYMORPHISM: Asset ki CalculateValue() yahan override ho rahi hai
        public override decimal CalculateValue()
        {
            return Quantity * CurrentPrice;
        }

        // Crypto mein buy karte waqt GasFee bhi lagti hai
        public override bool CanBuy(decimal amount, decimal walletBalance)
        {
            decimal totalCost = (amount * CurrentPrice) + GasFee
                                + (amount * CurrentPrice * NetworkFeePercent / 100);
            return amount > 0 && walletBalance >= totalCost;
        }

        // Market update mein crypto ki info aati hai
        public override string GetMarketUpdate()
        {
            Random rand = new Random();
            double changeValue = rand.NextDouble() * 10 - 5;

            return string.Format("{0} on {1}: ${2:F4} ({3:0.00}%) | Gas: ${4:F4} | DeFi: {5}",
                Symbol, Blockchain, CurrentPrice, changeValue, GasFee, (IsDefi ? "Yes" : "No"));
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                string.Format(",GasFee={0:F4},Blockchain={1},IsDeFi={2}", GasFee, Blockchain, IsDefi);
        }

        // Total cost calculate karta hai fees ke saath
        public decimal GetEffectiveCost(decimal amount)
        {
            return (amount * CurrentPrice) + GasFee
                    + (amount * CurrentPrice * NetworkFeePercent / 100);
        }
    }
}