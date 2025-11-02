using System.Collections.Generic;
using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface ITripRead
    {
        List<Destination> GetDestinationsByTrip(int tripId);
        List<Booking> GetBookingsByTrip(int tripId);
        List<ExpenseLog> GetExpensesByTrip(int tripId);
    }
}
