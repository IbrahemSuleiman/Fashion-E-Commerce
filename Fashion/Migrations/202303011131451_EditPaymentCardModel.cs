namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditPaymentCardModel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PaymentCards", "IDPaymentCard", c => c.String());
            DropColumn("dbo.Companies", "IDPaymentCard");
            DropColumn("dbo.Fashionests", "IDPaymentCard");
            DropColumn("dbo.Salesmen", "IDPaymentCard");
            DropColumn("dbo.Tailors", "IDPaymentCard");
            DropColumn("dbo.Visitors", "IDPaymentCard");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Visitors", "IDPaymentCard", c => c.Int(nullable: false));
            AddColumn("dbo.Tailors", "IDPaymentCard", c => c.Int(nullable: false));
            AddColumn("dbo.Salesmen", "IDPaymentCard", c => c.Int(nullable: false));
            AddColumn("dbo.Fashionests", "IDPaymentCard", c => c.Int(nullable: false));
            AddColumn("dbo.Companies", "IDPaymentCard", c => c.Int(nullable: false));
            DropColumn("dbo.PaymentCards", "IDPaymentCard");
        }
    }
}
