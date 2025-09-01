namespace ProjectBanHang.Migrations.ProDBContext
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeCustomerIdToUserIdInOrder : DbMigration
    {
        public override void Up()
        {
            RenameColumn("dbo.tb_Order", "CustomerId", "UserId");
            AddForeignKey("dbo.tb_Order", "UserId", "dbo.AspNetUsers", "Id", cascadeDelete: true);
            CreateIndex("dbo.tb_Order", "UserId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.tb_Order", new[] { "UserId" });
            DropForeignKey("dbo.tb_Order", "UserId", "dbo.AspNetUsers");
            RenameColumn("dbo.tb_Order", "UserId", "CustomerId");
        }
    }
}
