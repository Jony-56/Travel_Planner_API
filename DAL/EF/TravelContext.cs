using System.Data.Entity;
using DAL.EF.Tables;

namespace DAL.EF
{
    public class TravelContext : DbContext
    {
        public TravelContext() : base("name=TravelContext") { }

        public DbSet<Traveler> Travelers { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<ExpenseLog> ExpenseLogs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // EF6 convention-based many-to-many: Trip <-> Destination
            modelBuilder.Entity<Trip>()
                .HasMany(t => t.Destinations)
                .WithMany(d => d.Trips)
                .Map(m =>
                {
                    m.ToTable("TripDestinations");
                    m.MapLeftKey("TripId");
                    m.MapRightKey("DestinationId");
                });

            base.OnModelCreating(modelBuilder);
        }
    }
}
