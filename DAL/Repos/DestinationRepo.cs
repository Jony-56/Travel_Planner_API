using System.Collections.Generic;
using System.Linq;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repos
{
    public class DestinationRepo : Repo, IRepo<Destination, int, Destination>, IDestinationRead
    {
        public Destination Create(Destination obj)
        {
            db.Destinations.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Destination Update(Destination obj)
        {
            var existing = db.Destinations.Find(obj.Id);
            if (existing == null) return null;
            db.Entry(existing).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return existing;
        }

        public Destination Delete(int id)
        {
            var data = db.Destinations.Find(id);
            if (data != null)
            {
                db.Destinations.Remove(data);
                db.SaveChanges();
            }
            return data;
        }

        public Destination Get(int id)
        {
            return db.Destinations.Find(id);
        }

        public List<Destination> GetAll()
        {
            return db.Destinations.ToList();
        }

        public List<Destination> GetByCountry(string country)
        {
            var q = from d in db.Destinations
                    where d.Country == country
                    select d;
            return q.ToList();
        }
    }
}
