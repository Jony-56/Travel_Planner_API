using DAL.EF.Tables;
using DAL.Interfaces;
using DAL.Repos;

namespace DAL
{
    public static class DataAccessFactory
    {
        // Travelers
        public static IRepo<Traveler, int, Traveler> TravelerData() => new TravelerRepo();
        public static ITravelerRead TravelerRead() => new TravelerRepo();

        // Destinations
        public static IRepo<Destination, int, Destination> DestinationData() => new DestinationRepo();
        public static IDestinationRead DestinationRead() => new DestinationRepo();

        // Trips
        public static IRepo<Trip, int, Trip> TripData() => new TripRepo();
        public static ITripRead TripRead() => new TripRepo();

        // Bookings
        public static IRepo<Booking, int, Booking> BookingData() => new BookingRepo();
        public static IBookingRead BookingRead() => new BookingRepo();

        // Expenses
        public static IRepo<ExpenseLog, int, ExpenseLog> ExpenseData() => new ExpenseRepo();
        public static IExpenseRead ExpenseRead() => new ExpenseRepo();
    }
}
