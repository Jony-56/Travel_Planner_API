using System.Collections.Generic;
using System.Linq;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repos
{
    public class BookingRepo : Repo, IRepo<Booking, int, Booking>, IBookingRead
    {
        public Booking Create(Booking obj)
        {
            db.Bookings.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Booking Update(Booking obj)
        {
            var existing = db.Bookings.Find(obj.Id);
            if (existing == null) return null;
            db.Entry(existing).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return existing;
        }

        public Booking Delete(int id)
        {
            var data = db.Bookings.Find(id);
            if (data != null)
            {
                db.Bookings.Remove(data);
                db.SaveChanges();
            }
            return data;
        }

        public Booking Get(int id)
        {
            return db.Bookings.Find(id);
        }

        public List<Booking> GetAll()
        {
            return db.Bookings.ToList();
        }

        public List<Booking> GetByTrip(int tripId)
        {
            var q = from b in db.Bookings
                    where b.TripId == tripId
                    select b;
            return q.ToList();
        }
    }
}
