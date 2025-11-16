namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddLabletoPost : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Posts", "Label", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Posts", "Label");
        }
    }
}
