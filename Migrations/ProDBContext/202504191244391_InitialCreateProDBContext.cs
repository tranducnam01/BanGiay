namespace ProjectBanHang.Migrations.ProDBContext
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreateProDBContext : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.tb_ADY",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 255),
                        Description = c.String(),
                        Image = c.String(maxLength: 255),
                        Link = c.String(maxLength: 255),
                        Type = c.String(maxLength: 50),
                        CreatedBy = c.String(maxLength: 50),
                        CreatedDate = c.DateTime(),
                        ModifiedBy = c.String(maxLength: 50),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.tb_Brand",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 255),
                        Description = c.String(),
                        Link = c.String(maxLength: 255),
                        Country = c.String(maxLength: 100),
                        SeoTitle = c.String(maxLength: 255),
                        SeoDescription = c.String(),
                        SeoKeywords = c.String(),
                        Alias = c.String(maxLength: 255),
                        IsActive = c.Boolean(nullable: false),
                        CreatedBy = c.String(maxLength: 50),
                        CreatedDate = c.DateTime(),
                        ModifiedBy = c.String(maxLength: 50),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.tb_Product",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 255),
                        ProductCode = c.String(maxLength: 50),
                        Description = c.String(),
                        Detail = c.String(),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountPrice = c.Decimal(precision: 18, scale: 2),
                        DiscountPercentage = c.Int(),
                        IsHome = c.Boolean(nullable: false),
                        IsSale = c.Boolean(nullable: false),
                        IsFeature = c.Boolean(nullable: false),
                        IsHot = c.Boolean(nullable: false),
                        ProductCategoryId = c.Int(nullable: false),
                        BrandId = c.Int(),
                        SeoTitle = c.String(maxLength: 255),
                        SeoDescription = c.String(),
                        SeoKeywords = c.String(),
                        CreatedBy = c.String(maxLength: 50),
                        CreatedDate = c.DateTime(),
                        ModifiedBy = c.String(maxLength: 50),
                        ModifiedDate = c.DateTime(),
                        Alias = c.String(maxLength: 255),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_ProductCategory", t => t.ProductCategoryId, cascadeDelete: true)
                .ForeignKey("dbo.tb_Brand", t => t.BrandId)
                .Index(t => t.ProductCategoryId)
                .Index(t => t.BrandId);
            
            CreateTable(
                "dbo.tb_CartDetail",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CartId = c.Int(nullable: false),
                        ProductId = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_Cart", t => t.CartId, cascadeDelete: true)
                .ForeignKey("dbo.tb_Product", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.CartId)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.tb_Cart",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        CreatedBy = c.String(maxLength: 50),
                        CreatedDate = c.DateTime(),
                        ModifiedDate = c.DateTime(),
                        ModifiedBy = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.tb_OrderDetail",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        ProductId = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Quantity = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_Order", t => t.OrderId, cascadeDelete: true)
                .ForeignKey("dbo.tb_Product", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.OrderId)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.tb_Order",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CustomerId = c.String(maxLength: 128),
                        CustomerName = c.String(nullable: false, maxLength: 255),
                        Phone = c.String(nullable: false, maxLength: 20),
                        Address = c.String(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Quantity = c.Int(nullable: false),
                        CreatedBy = c.String(maxLength: 50),
                        CreatedDate = c.DateTime(),
                        ModifiedDate = c.DateTime(),
                        ModifiedBy = c.String(maxLength: 50),
                        TypePayment = c.String(maxLength: 50),
                        Email = c.String(nullable: false, maxLength: 255),
                        Status = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.tb_Payment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMethod = c.String(maxLength: 50),
                        Status = c.String(maxLength: 50),
                        PaymentDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_Order", t => t.OrderId, cascadeDelete: true)
                .Index(t => t.OrderId);
            
            CreateTable(
                "dbo.tb_ProductCategory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 255),
                        Description = c.String(),
                        Icon = c.String(maxLength: 255),
                        ParentId = c.Int(),
                        DisplayOrder = c.Int(nullable: false),
                        SeoTitle = c.String(maxLength: 255),
                        SeoDescription = c.String(),
                        SeoKeywords = c.String(),
                        Alias = c.String(maxLength: 255),
                        IsActive = c.Boolean(nullable: false),
                        CreatedBy = c.String(maxLength: 50),
                        CreatedDate = c.DateTime(),
                        ModifiedBy = c.String(maxLength: 50),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_ProductCategory", t => t.ParentId)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.tb_ProductImage",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        Image = c.String(maxLength: 255),
                        IsDefault = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_Product", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.tb_ProductVariant",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        Size = c.String(maxLength: 50),
                        Color = c.String(maxLength: 50),
                        StockQuantity = c.Int(nullable: false),
                        VariantPrice = c.Decimal(precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_Product", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.tb_Review",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        UserId = c.String(maxLength: 128),
                        UserName = c.String(maxLength: 50),
                        FullName = c.String(maxLength: 255),
                        Email = c.String(maxLength: 255),
                        Content = c.String(),
                        Rate = c.Int(nullable: false),
                        IsApproved = c.Boolean(nullable: false),
                        Reply = c.String(),
                        ReplyDate = c.DateTime(),
                        CreatedDate = c.DateTime(nullable: false),
                        Avatar = c.String(maxLength: 255),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_Product", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.tb_Wishlist",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        UserId = c.String(maxLength: 128),
                        CreatedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_Product", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.tb_Contact",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 255),
                        Email = c.String(nullable: false, maxLength: 255),
                        Website = c.String(maxLength: 255),
                        Message = c.String(),
                        IsRead = c.Boolean(nullable: false),
                        CreatedBy = c.String(maxLength: 50),
                        CreatedDate = c.DateTime(),
                        ModifiedBy = c.String(maxLength: 50),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.tb_News",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 255),
                        Summary = c.String(),
                        Content = c.String(),
                        Image = c.String(maxLength: 255),
                        NewsCategoryId = c.Int(nullable: false),
                        IsPublished = c.Boolean(nullable: false),
                        PublishedDate = c.DateTime(),
                        Author = c.String(maxLength: 50),
                        SeoTitle = c.String(maxLength: 255),
                        SeoDescription = c.String(),
                        SeoKeywords = c.String(),
                        CreatedBy = c.String(maxLength: 50),
                        CreatedDate = c.DateTime(),
                        ModifiedBy = c.String(maxLength: 50),
                        ModifiedDate = c.DateTime(),
                        Alias = c.String(maxLength: 255),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NewsCategory", t => t.NewsCategoryId, cascadeDelete: true)
                .Index(t => t.NewsCategoryId);
            
            CreateTable(
                "dbo.NewsCategory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 255),
                        Description = c.String(),
                        ParentId = c.Int(),
                        SeoTitle = c.String(maxLength: 255),
                        SeoDescription = c.String(),
                        SeoKeywords = c.String(),
                        Alias = c.String(maxLength: 255),
                        IsActive = c.Boolean(nullable: false),
                        CreatedBy = c.String(maxLength: 50),
                        CreatedDate = c.DateTime(),
                        ModifiedBy = c.String(maxLength: 50),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NewsCategory", t => t.ParentId)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.tb_Promotion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 255),
                        Description = c.String(),
                        DiscountPercentage = c.Int(nullable: false),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.tb_Subscribe",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Email = c.String(nullable: false, maxLength: 255),
                        CreatedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.tb_SystemSetting",
                c => new
                    {
                        SettingKey = c.String(nullable: false, maxLength: 50),
                        SettingValue = c.String(),
                        SettingDescription = c.String(),
                    })
                .PrimaryKey(t => t.SettingKey);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.NewsCategory", "ParentId", "dbo.NewsCategory");
            DropForeignKey("dbo.tb_News", "NewsCategoryId", "dbo.NewsCategory");
            DropForeignKey("dbo.tb_Product", "BrandId", "dbo.tb_Brand");
            DropForeignKey("dbo.tb_Wishlist", "ProductId", "dbo.tb_Product");
            DropForeignKey("dbo.tb_Review", "ProductId", "dbo.tb_Product");
            DropForeignKey("dbo.tb_ProductVariant", "ProductId", "dbo.tb_Product");
            DropForeignKey("dbo.tb_ProductImage", "ProductId", "dbo.tb_Product");
            DropForeignKey("dbo.tb_Product", "ProductCategoryId", "dbo.tb_ProductCategory");
            DropForeignKey("dbo.tb_ProductCategory", "ParentId", "dbo.tb_ProductCategory");
            DropForeignKey("dbo.tb_OrderDetail", "ProductId", "dbo.tb_Product");
            DropForeignKey("dbo.tb_Payment", "OrderId", "dbo.tb_Order");
            DropForeignKey("dbo.tb_OrderDetail", "OrderId", "dbo.tb_Order");
            DropForeignKey("dbo.tb_CartDetail", "ProductId", "dbo.tb_Product");
            DropForeignKey("dbo.tb_CartDetail", "CartId", "dbo.tb_Cart");
            DropIndex("dbo.NewsCategory", new[] { "ParentId" });
            DropIndex("dbo.tb_News", new[] { "NewsCategoryId" });
            DropIndex("dbo.tb_Wishlist", new[] { "ProductId" });
            DropIndex("dbo.tb_Review", new[] { "ProductId" });
            DropIndex("dbo.tb_ProductVariant", new[] { "ProductId" });
            DropIndex("dbo.tb_ProductImage", new[] { "ProductId" });
            DropIndex("dbo.tb_ProductCategory", new[] { "ParentId" });
            DropIndex("dbo.tb_Payment", new[] { "OrderId" });
            DropIndex("dbo.tb_OrderDetail", new[] { "ProductId" });
            DropIndex("dbo.tb_OrderDetail", new[] { "OrderId" });
            DropIndex("dbo.tb_CartDetail", new[] { "ProductId" });
            DropIndex("dbo.tb_CartDetail", new[] { "CartId" });
            DropIndex("dbo.tb_Product", new[] { "BrandId" });
            DropIndex("dbo.tb_Product", new[] { "ProductCategoryId" });
            DropTable("dbo.tb_SystemSetting");
            DropTable("dbo.tb_Subscribe");
            DropTable("dbo.tb_Promotion");
            DropTable("dbo.NewsCategory");
            DropTable("dbo.tb_News");
            DropTable("dbo.tb_Contact");
            DropTable("dbo.tb_Wishlist");
            DropTable("dbo.tb_Review");
            DropTable("dbo.tb_ProductVariant");
            DropTable("dbo.tb_ProductImage");
            DropTable("dbo.tb_ProductCategory");
            DropTable("dbo.tb_Payment");
            DropTable("dbo.tb_Order");
            DropTable("dbo.tb_OrderDetail");
            DropTable("dbo.tb_Cart");
            DropTable("dbo.tb_CartDetail");
            DropTable("dbo.tb_Product");
            DropTable("dbo.tb_Brand");
            DropTable("dbo.tb_ADY");
        }
    }
}
