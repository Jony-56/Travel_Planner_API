using System;
using System.Collections.Generic;
using System.Linq;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repos
{
    public class ExpenseRepo : Repo, IRepo<ExpenseLog, int, ExpenseLog>, IExpenseRead
    {
        public ExpenseLog Create(ExpenseLog obj)
        {
            db.ExpenseLogs.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public ExpenseLog Update(ExpenseLog obj)
        {
            var existing = db.ExpenseLogs.Find(obj.Id);
            if (existing == null) return null;
            db.Entry(existing).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return existing;
        }

        public ExpenseLog Delete(int id)
        {
            var data = db.ExpenseLogs.Find(id);
            if (data != null)
            {
                db.ExpenseLogs.Remove(data);
                db.SaveChanges();
            }
            return data;
        }

        public ExpenseLog Get(int id)
        {
            return db.ExpenseLogs.Find(id);
        }

        public List<ExpenseLog> GetAll()
        {
            return db.ExpenseLogs.ToList();
        }

        public List<ExpenseLog> GetByTrip(int tripId)
        {
            var q = from e in db.ExpenseLogs
                    where e.TripId == tripId
                    select e;
            return q.ToList();
        }

        public List<ExpenseLog> GetByTripAndDateRange(int tripId, DateTime start, DateTime end)
        {
            var q = from e in db.ExpenseLogs
                    where e.TripId == tripId
                       && e.Date >= start
                       && e.Date <= end
                    select e;
            return q.ToList();
        }
    }
}
