namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PostModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Posts",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        imagePath = c.String(),
                        date = c.Int(nullable: false),
                        Notes = c.Int(nullable: false),
                        Price = c.Int(nullable: false),
                        Category = c.Int(nullable: false),
                        Company_Id = c.Int(),
                        Fashionest_id = c.Int(),
                        Salesman_id = c.Int(),
                        Tailor_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Companies", t => t.Company_Id)
                .ForeignKey("dbo.Fashionests", t => t.Fashionest_id)
                .ForeignKey("dbo.Salesmen", t => t.Salesman_id)
                .ForeignKey("dbo.Tailors", t => t.Tailor_id)
                .Index(t => t.Company_Id)
                .Index(t => t.Fashionest_id)
                .Index(t => t.Salesman_id)
                .Index(t => t.Tailor_id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Posts", "Tailor_id", "dbo.Tailors");
            DropForeignKey("dbo.Posts", "Salesman_id", "dbo.Salesmen");
            DropForeignKey("dbo.Posts", "Fashionest_id", "dbo.Fashionests");
            DropForeignKey("dbo.Posts", "Company_Id", "dbo.Companies");
            DropIndex("dbo.Posts", new[] { "Tailor_id" });
            DropIndex("dbo.Posts", new[] { "Salesman_id" });
            DropIndex("dbo.Posts", new[] { "Fashionest_id" });
            DropIndex("dbo.Posts", new[] { "Company_Id" });
            DropTable("dbo.Posts");
        }
    }
}
