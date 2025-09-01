namespace ProjectBanHang.Migrations.ProDBContext
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateProductImageToBinary : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.tb_ProductImage", "ImageData", c => c.Binary());
            DropColumn("dbo.tb_ProductImage", "Image");
        }
        
        public override void Down()
        {
            AddColumn("dbo.tb_ProductImage", "Image", c => c.String(maxLength: 255));
            DropColumn("dbo.tb_ProductImage", "ImageData");
        }
    }
}
