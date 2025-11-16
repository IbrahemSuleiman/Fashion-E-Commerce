namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SalesmanModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Salesmen",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        WorkLocation = c.String(),
                        Blog = c.String(),
                        Email = c.String(),
                        userRole = c.String(),
                        RegistrationDate = c.DateTime(nullable: false),
                        IDSalesman = c.String(nullable: false),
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
            DropTable("dbo.Salesmen");
        }
    }
}
