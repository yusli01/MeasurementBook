namespace MeasurementBook.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FirstName = c.String(),
                        LastName = c.String(),
                        PhoneNumber = c.String(),
                        Address = c.String(),
                        Length = c.String(),
                        Burst = c.String(),
                        UppBurst = c.String(),
                        RUppBurst = c.String(),
                        BurstPoint = c.String(),
                        UndBurst = c.String(),
                        RUndBurst = c.String(),
                        Waist = c.String(),
                        Shoulder = c.String(),
                        Hip = c.String(),
                        QuataLength = c.String(),
                        HalfLength = c.String(),
                        Sleeve = c.String(),
                        RSleeve = c.String(),
                        Neck = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Customers");
        }
    }
}
