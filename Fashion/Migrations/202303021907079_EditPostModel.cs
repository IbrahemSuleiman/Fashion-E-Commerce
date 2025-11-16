namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditPostModel : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Posts", "date", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Posts", "Notes", c => c.String());
            AlterColumn("dbo.Posts", "Category", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Posts", "Category", c => c.Int(nullable: false));
            AlterColumn("dbo.Posts", "Notes", c => c.Int(nullable: false));
            AlterColumn("dbo.Posts", "date", c => c.Int(nullable: false));
        }
    }
}
