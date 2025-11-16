namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CompanyModel1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Companies", "Email", c => c.String());
            AddColumn("dbo.Companies", "CompanyID", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Companies", "CompanyID");
            DropColumn("dbo.Companies", "Email");
        }
    }
}
