namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addOwnertoPost : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Posts", "Owner", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Posts", "Owner");
        }
    }
}
