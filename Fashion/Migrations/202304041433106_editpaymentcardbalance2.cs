namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class editpaymentcardbalance2 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.PaymentCards", "Balance", c => c.Single(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.PaymentCards", "Balance", c => c.Int(nullable: false));
        }
    }
}
