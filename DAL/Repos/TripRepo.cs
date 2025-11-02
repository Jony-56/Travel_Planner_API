using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repos
{
    public class TripRepo : Repo, IRepo<Trip, int, Trip>, ITripRead
    {
        public Trip Create(Trip obj)
        {
            // optionally attach Traveler if needed
            db.Trips.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Trip Update(Trip obj)
        {
            var existing = db.Trips.Find(obj.Id);
            if (existing == null) return null;
            db.Entry(existing).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return existing;
        }

        public Trip Delete(int id)
        {
            var data = db.Trips.Find(id);
            if (data != null)
            {
                db.Trips.Remove(data);
                db.SaveChanges();
            }
            return data;
        }

        public Trip Get(int id)
        {
            // include related collections for convenience (still data access)
            return db.Trips
                     .Include(t => t.Traveler)
                     .Include(t => t.Destinations)
                     .Include(t => t.Bookings)
                     .Include(t => t.Expenses)
                     .FirstOrDefault(t => t.Id == id);
        }

        public List<Trip> GetAll()
        {
            return db.Trips.ToList();
        }

        public List<Destination> GetDestinationsByTrip(int tripId)
        {
           
        }

        public List<Booking> GetBookingsByTrip(int tripId)
        {
          
        }

        public List<ExpenseLog> GetExpensesByTrip(int tripId)
        {
        }
    }
}
