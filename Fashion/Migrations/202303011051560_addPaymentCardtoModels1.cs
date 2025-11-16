namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addPaymentCardtoModels1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Companies", "IDPaymentCard", c => c.Int(nullable: false));
            AlterColumn("dbo.Fashionests", "IDPaymentCard", c => c.Int(nullable: false));
            AlterColumn("dbo.Salesmen", "IDPaymentCard", c => c.Int(nullable: false));
            AlterColumn("dbo.Tailors", "IDPaymentCard", c => c.Int(nullable: false));
            AlterColumn("dbo.Visitors", "IDPaymentCard", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Visitors", "IDPaymentCard", c => c.String());
            AlterColumn("dbo.Tailors", "IDPaymentCard", c => c.String());
            AlterColumn("dbo.Salesmen", "IDPaymentCard", c => c.String());
            AlterColumn("dbo.Fashionests", "IDPaymentCard", c => c.String());
            AlterColumn("dbo.Companies", "IDPaymentCard", c => c.String());
        }
    }
}
