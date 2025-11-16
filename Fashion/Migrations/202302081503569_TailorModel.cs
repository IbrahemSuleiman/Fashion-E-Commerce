namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TailorModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tailors",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        WorkLocation = c.String(),
                        Blog = c.String(),
                        IDTailor = c.String(nullable: false),
                        firstName = c.String(),
                        lastName = c.String(),
                        gender = c.String(),
                        DOB = c.DateTime(nullable: false),
                        address = c.String(),
                        phoneNumber = c.String(),
                        NationalId = c.String(),
                        imagePath = c.String(),
                    })
                .PrimaryKey(t => t.id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tailors");
        }
    }
}
