namespace ProjectBanHang.Migrations.ProDBContext
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveVariantProductsTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.VariantProducts", "ProductID", "dbo.Products");
            DropIndex("dbo.VariantProducts", new[] { "ProductID" });
            DropTable("dbo.VariantProducts");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.VariantProducts",
                c => new
                    {
                        VariantID = c.Long(nullable: false, identity: true),
                        ProductID = c.Long(nullable: false),
                        Size = c.Long(nullable: false),
                        Quantity = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.VariantID);
            
            CreateIndex("dbo.VariantProducts", "ProductID");
            AddForeignKey("dbo.VariantProducts", "ProductID", "dbo.Products", "ProductID", cascadeDelete: true);
        }
    }
}
