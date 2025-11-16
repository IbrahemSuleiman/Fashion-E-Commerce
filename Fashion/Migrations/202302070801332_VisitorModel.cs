namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class VisitorModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Visitors",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        Email = c.String(),
                        userRole = c.String(),
                        RegistrationDate = c.DateTime(nullable: false),
                        IDUser = c.String(nullable: false),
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
            
            AddColumn("dbo.AspNetUsers", "UserRole", c => c.String());
            AddColumn("dbo.AspNetUsers", "RegistrationDate", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "RegistrationDate");
            DropColumn("dbo.AspNetUsers", "UserRole");
            DropTable("dbo.Visitors");
        }
    }
}
