namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class cartmodel1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Carts",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        IDCart = c.String(),
                    })
                .PrimaryKey(t => t.id);
            
            AddColumn("dbo.Posts", "Cart_id", c => c.Int());
            CreateIndex("dbo.Posts", "Cart_id");
            AddForeignKey("dbo.Posts", "Cart_id", "dbo.Carts", "id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Posts", "Cart_id", "dbo.Carts");
            DropIndex("dbo.Posts", new[] { "Cart_id" });
            DropColumn("dbo.Posts", "Cart_id");
            DropTable("dbo.Carts");
        }
    }
}
