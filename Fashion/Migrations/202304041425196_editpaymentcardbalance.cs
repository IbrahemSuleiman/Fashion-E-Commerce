namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class editpaymentcardbalance : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.PaymentCards", "Balance", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.PaymentCards", "Balance", c => c.String());
        }
    }
}
