using System.Collections.Generic;
using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IDestinationRead
    {
        List<Destination> GetByCountry(string country);
    }
}
