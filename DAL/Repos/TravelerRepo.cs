using System.Collections.Generic;
using System.Linq;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repos
{
    public class TravelerRepo : Repo, IRepo<Traveler, int, Traveler>, ITravelerRead
    {
        public Traveler Create(Traveler obj)
        {
            db.Travelers.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Traveler Update(Traveler obj)
        {
            var existing = db.Travelers.Find(obj.Id);
            if (existing == null) return null;
            db.Entry(existing).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return existing;
        }

        public Traveler Delete(int id)
        {
            var data = db.Travelers.Find(id);
            if (data != null)
            {
                db.Travelers.Remove(data);
                db.SaveChanges();
            }
            return data;
        }

        public Traveler Get(int id)
        {
            return db.Travelers.Find(id);
        }

        public List<Traveler> GetAll()
        {
            return db.Travelers.ToList();
        }

        public List<Trip> GetTripsByTraveler(int travelerId)
        {
            var q = from t in db.Trips
                    where t.TravelerId == travelerId
                    select t;
            return q.ToList();
        }
    }
}
