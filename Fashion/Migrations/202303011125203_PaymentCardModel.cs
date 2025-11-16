namespace Fashion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PaymentCardModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PaymentCards",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        Balance = c.String(),
                        CardNumber = c.String(),
                    })
                .PrimaryKey(t => t.id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.PaymentCards");
        }
    }
}
