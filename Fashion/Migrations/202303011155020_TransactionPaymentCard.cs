namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TransactionPaymentCard : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Transactions", "PaymentCard_id", c => c.Int());
            AddColumn("dbo.Transactions", "PaymentCard_id1", c => c.Int());
            CreateIndex("dbo.Transactions", "PaymentCard_id");
            CreateIndex("dbo.Transactions", "PaymentCard_id1");
            AddForeignKey("dbo.Transactions", "PaymentCard_id", "dbo.PaymentCards", "id");
            AddForeignKey("dbo.Transactions", "PaymentCard_id1", "dbo.PaymentCards", "id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Transactions", "PaymentCard_id1", "dbo.PaymentCards");
            DropForeignKey("dbo.Transactions", "PaymentCard_id", "dbo.PaymentCards");
            DropIndex("dbo.Transactions", new[] { "PaymentCard_id1" });
            DropIndex("dbo.Transactions", new[] { "PaymentCard_id" });
            DropColumn("dbo.Transactions", "PaymentCard_id1");
            DropColumn("dbo.Transactions", "PaymentCard_id");
        }
    }
}
