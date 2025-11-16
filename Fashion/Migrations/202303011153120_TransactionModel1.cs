namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TransactionModel1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Transactions",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        cash = c.Int(nullable: false),
                        transactionDate = c.DateTime(nullable: false),
                        IDTransaction = c.String(),
                        sourceCard_id = c.Int(),
                        targetCard_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.PaymentCards", t => t.sourceCard_id)
                .ForeignKey("dbo.PaymentCards", t => t.targetCard_id)
                .Index(t => t.sourceCard_id)
                .Index(t => t.targetCard_id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Transactions", "targetCard_id", "dbo.PaymentCards");
            DropForeignKey("dbo.Transactions", "sourceCard_id", "dbo.PaymentCards");
            DropIndex("dbo.Transactions", new[] { "targetCard_id" });
            DropIndex("dbo.Transactions", new[] { "sourceCard_id" });
            DropTable("dbo.Transactions");
        }
    }
}
