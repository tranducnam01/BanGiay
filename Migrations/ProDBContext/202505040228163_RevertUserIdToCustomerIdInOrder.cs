namespace ProjectBanHang.Migrations.ProDBContext
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RevertUserIdToCustomerIdInOrder : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.tb_Order", new[] { "UserId" });
            DropForeignKey("dbo.tb_Order", "UserId", "dbo.AspNetUsers");
            RenameColumn("dbo.tb_Order", "UserId", "CustomerId");
        }
        
        public override void Down()
        {
            RenameColumn("dbo.tb_Order", "CustomerId", "UserId");
            AddForeignKey("dbo.tb_Order", "UserId", "dbo.AspNetUsers", "Id", cascadeDelete: true);
            CreateIndex("dbo.tb_Order", "UserId");
        }
    }
}
