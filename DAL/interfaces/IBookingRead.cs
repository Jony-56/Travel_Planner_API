using System.Collections.Generic;
using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IBookingRead
    {
        List<Booking> GetByTrip(int tripId);
    }
}
