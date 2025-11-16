namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactorFashionest1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Fashionests", "IDFashionest", c => c.String(nullable: false));
            DropColumn("dbo.Fashionests", "IDUser");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Fashionests", "IDUser", c => c.String(nullable: false));
            DropColumn("dbo.Fashionests", "IDFashionest");
        }
    }
}
