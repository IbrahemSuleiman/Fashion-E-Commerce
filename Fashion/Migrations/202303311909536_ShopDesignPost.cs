namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ShopDesignPost : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Posts", "IDPost", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Posts", "IDPost");
        }
    }
}
