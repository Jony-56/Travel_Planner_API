namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TableAdded : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bookings",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Type = c.String(),
                        Details = c.String(),
                        Cost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TripId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Trips", t => t.TripId, cascadeDelete: true)
                .Index(t => t.TripId);
            
            CreateTable(
                "dbo.Trips",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TravelerId = c.Int(nullable: false),
                        TripName = c.String(),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Travelers", t => t.TravelerId, cascadeDelete: true)
                .Index(t => t.TravelerId);
            
            CreateTable(
                "dbo.Destinations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 160),
                        Country = c.String(maxLength: 120),
                        AverageCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Weather = c.String(maxLength: 60),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ExpenseLogs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TripId = c.Int(nullable: false),
                        Category = c.String(nullable: false, maxLength: 60),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Trips", t => t.TripId, cascadeDelete: true)
                .Index(t => t.TripId);
            
            CreateTable(
                "dbo.Travelers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Email = c.String(nullable: false, maxLength: 160),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TripDestinations",
                c => new
                    {
                        TripId = c.Int(nullable: false),
                        DestinationId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.TripId, t.DestinationId })
                .ForeignKey("dbo.Trips", t => t.TripId, cascadeDelete: true)
                .ForeignKey("dbo.Destinations", t => t.DestinationId, cascadeDelete: true)
                .Index(t => t.TripId)
                .Index(t => t.DestinationId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Trips", "TravelerId", "dbo.Travelers");
            DropForeignKey("dbo.ExpenseLogs", "TripId", "dbo.Trips");
            DropForeignKey("dbo.TripDestinations", "DestinationId", "dbo.Destinations");
            DropForeignKey("dbo.TripDestinations", "TripId", "dbo.Trips");
            DropForeignKey("dbo.Bookings", "TripId", "dbo.Trips");
            DropIndex("dbo.TripDestinations", new[] { "DestinationId" });
            DropIndex("dbo.TripDestinations", new[] { "TripId" });
            DropIndex("dbo.ExpenseLogs", new[] { "TripId" });
            DropIndex("dbo.Trips", new[] { "TravelerId" });
            DropIndex("dbo.Bookings", new[] { "TripId" });
            DropTable("dbo.TripDestinations");
            DropTable("dbo.Travelers");
            DropTable("dbo.ExpenseLogs");
            DropTable("dbo.Destinations");
            DropTable("dbo.Trips");
            DropTable("dbo.Bookings");
        }
    }
}
