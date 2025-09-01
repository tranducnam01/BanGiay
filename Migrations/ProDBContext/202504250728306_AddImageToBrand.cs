namespace ProjectBanHang.Migrations.ProDBContext
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImageToBrand : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.tb_Brand", "Image", c => c.Binary());
        }
        
        public override void Down()
        {
            DropColumn("dbo.tb_Brand", "Image");
        }
    }
}
