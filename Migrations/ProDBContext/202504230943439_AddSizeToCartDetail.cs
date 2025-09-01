namespace ProjectBanHang.Migrations.ProDBContext
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSizeToCartDetail : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.tb_CartDetail", "Size", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            DropColumn("dbo.tb_CartDetail", "Size");
        }
    }
}
