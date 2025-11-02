using System.Collections.Generic;
using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface ITravelerRead
    {
        List<Trip> GetTripsByTraveler(int travelerId);
    }
}
