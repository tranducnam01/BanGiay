namespace ProjectBanHang.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddFullNameAndAvatarToAspNetUsers : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "FullName", c => c.String());
            AddColumn("dbo.AspNetUsers", "Avatar", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "Avatar");
            DropColumn("dbo.AspNetUsers", "FullName");
        }
    }
}
