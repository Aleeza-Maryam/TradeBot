namespace TradeBot.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveUserNavigation : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CryptoAssets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        GasFee = c.Decimal(nullable: false, precision: 18, scale: 8),
                        NetworkFeePercent = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Blockchain = c.String(maxLength: 50),
                        IsDefi = c.Boolean(nullable: false),
                        PortfolioId = c.Int(nullable: false),
                        Name = c.String(maxLength: 100),
                        LastUpdated = c.DateTime(nullable: false),
                        Symbol = c.String(nullable: false, maxLength: 20),
                        CurrentPrice = c.Decimal(nullable: false, precision: 18, scale: 8),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 8),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portfolios", t => t.PortfolioId, cascadeDelete: true)
                .Index(t => t.PortfolioId);
            
            CreateTable(
                "dbo.Portfolios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Name = c.String(maxLength: 100),
                        CreatedAt = c.DateTime(nullable: false),
                        Wallet_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Wallets", t => t.Wallet_Id)
                .Index(t => t.Wallet_Id);
            
            CreateTable(
                "dbo.StockAssets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DividendYield = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PriceEarningsRatio = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Exchange = c.String(maxLength: 20),
                        Sector = c.String(maxLength: 50),
                        CommissionFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PortfolioId = c.Int(nullable: false),
                        Name = c.String(maxLength: 100),
                        LastUpdated = c.DateTime(nullable: false),
                        Symbol = c.String(nullable: false, maxLength: 20),
                        CurrentPrice = c.Decimal(nullable: false, precision: 18, scale: 4),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 4),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portfolios", t => t.PortfolioId, cascadeDelete: true)
                .Index(t => t.PortfolioId);
            
            CreateTable(
                "dbo.Transactions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PortfolioId = c.Int(nullable: false),
                        AssetSymbol = c.String(nullable: false, maxLength: 20),
                        AssetType = c.String(maxLength: 20),
                        Type = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 8),
                        PricePerUnit = c.Decimal(nullable: false, precision: 18, scale: 8),
                        TotalCost = c.Decimal(nullable: false, precision: 18, scale: 4),
                        FeeApplied = c.Decimal(nullable: false, precision: 18, scale: 8),
                        Timestamp = c.DateTime(nullable: false),
                        Notes = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portfolios", t => t.PortfolioId, cascadeDelete: true)
                .Index(t => t.PortfolioId);
            
            CreateTable(
                "dbo.Wallets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PortfolioId = c.Int(nullable: false),
                        Balance = c.Decimal(nullable: false, precision: 18, scale: 4),
                        Currency = c.String(maxLength: 10),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portfolios", t => t.PortfolioId)
                .Index(t => t.PortfolioId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Username = c.String(nullable: false, maxLength: 50),
                        PasswordHash = c.String(nullable: false),
                        Email = c.String(nullable: false, maxLength: 150),
                        CreatedAt = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        Portfolio_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portfolios", t => t.Portfolio_Id)
                .Index(t => t.Portfolio_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Users", "Portfolio_Id", "dbo.Portfolios");
            DropForeignKey("dbo.CryptoAssets", "PortfolioId", "dbo.Portfolios");
            DropForeignKey("dbo.Portfolios", "Wallet_Id", "dbo.Wallets");
            DropForeignKey("dbo.Wallets", "PortfolioId", "dbo.Portfolios");
            DropForeignKey("dbo.Transactions", "PortfolioId", "dbo.Portfolios");
            DropForeignKey("dbo.StockAssets", "PortfolioId", "dbo.Portfolios");
            DropIndex("dbo.Users", new[] { "Portfolio_Id" });
            DropIndex("dbo.Wallets", new[] { "PortfolioId" });
            DropIndex("dbo.Transactions", new[] { "PortfolioId" });
            DropIndex("dbo.StockAssets", new[] { "PortfolioId" });
            DropIndex("dbo.Portfolios", new[] { "Wallet_Id" });
            DropIndex("dbo.CryptoAssets", new[] { "PortfolioId" });
            DropTable("dbo.Users");
            DropTable("dbo.Wallets");
            DropTable("dbo.Transactions");
            DropTable("dbo.StockAssets");
            DropTable("dbo.Portfolios");
            DropTable("dbo.CryptoAssets");
        }
    }
}
