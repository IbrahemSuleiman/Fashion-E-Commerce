namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactorFashionest : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Fashionests", "Email", c => c.String());
            AddColumn("dbo.Fashionests", "userRole", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Fashionests", "userRole");
            DropColumn("dbo.Fashionests", "Email");
        }
    }
}
