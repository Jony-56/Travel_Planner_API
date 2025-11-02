using System;
using System.Collections.Generic;
using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IExpenseRead
    {
        List<ExpenseLog> GetByTrip(int tripId);
        List<ExpenseLog> GetByTripAndDateRange(int tripId, DateTime start, DateTime end);
    }
}
