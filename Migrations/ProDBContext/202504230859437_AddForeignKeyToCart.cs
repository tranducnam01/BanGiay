namespace ProjectBanHang.Migrations.ProDBContext
{
    using System.Data.Entity.Migrations;

    public partial class AddForeignKeyToCart : DbMigration
    {
        public override void Up()
        {
            AddForeignKey("dbo.tb_Cart", "UserId", "dbo.AspNetUsers", "Id", cascadeDelete: true);
            CreateIndex("dbo.tb_Cart", "UserId");
        }

        public override void Down()
        {
            DropIndex("dbo.tb_Cart", new[] { "UserId" });
            DropForeignKey("dbo.tb_Cart", "UserId", "dbo.AspNetUsers");
        }
    }
}