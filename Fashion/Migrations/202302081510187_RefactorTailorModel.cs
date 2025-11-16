namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactorTailorModel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tailors", "Email", c => c.String());
            AddColumn("dbo.Tailors", "userRole", c => c.String());
            AddColumn("dbo.Tailors", "RegistrationDate", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tailors", "RegistrationDate");
            DropColumn("dbo.Tailors", "userRole");
            DropColumn("dbo.Tailors", "Email");
        }
    }
}
