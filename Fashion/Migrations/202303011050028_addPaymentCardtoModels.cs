namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addPaymentCardtoModels : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Companies", "IDPaymentCard", c => c.String());
            AddColumn("dbo.Fashionests", "IDPaymentCard", c => c.String());
            AddColumn("dbo.Salesmen", "IDPaymentCard", c => c.String());
            AddColumn("dbo.Tailors", "IDPaymentCard", c => c.String());
            AddColumn("dbo.Visitors", "IDPaymentCard", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Visitors", "IDPaymentCard");
            DropColumn("dbo.Tailors", "IDPaymentCard");
            DropColumn("dbo.Salesmen", "IDPaymentCard");
            DropColumn("dbo.Fashionests", "IDPaymentCard");
            DropColumn("dbo.Companies", "IDPaymentCard");
        }
    }
}
