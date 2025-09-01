namespace ProjectBanHang.Migrations.ProDBContext
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveProductsTable1 : DbMigration
    {
        public override void Up()
        {
            DropTable("dbo.Brands");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Brands",
                c => new
                    {
                        BrandID = c.Long(nullable: false, identity: true),
                        BrandName = c.String(),
                        Logo = c.String(),
                    })
                .PrimaryKey(t => t.BrandID);
            
        }
    }
}
