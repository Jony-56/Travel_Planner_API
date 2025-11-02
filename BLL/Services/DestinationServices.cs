using AutoMapper;
using BLL.DTOs;
using BLL.Helpers;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class DestinationServices
    {
        private static Mapper mapper = MapperConfig.GetMapper();

        // 🔹 Create
        public static DestinationDTO Create(DestinationDTO dto)
        {
            var entity = mapper.Map<Destination>(dto);
            var created = DataAccessFactory.DestinationData().Create(entity);
            return mapper.Map<DestinationDTO>(created);
        }

        // 🔹 Read All
        public static List<DestinationDTO> GetAll()
        {
            var data = DataAccessFactory.DestinationData().GetAll();
            return mapper.Map<List<DestinationDTO>>(data);
        }

        // 🔹 Read by ID
        public static DestinationDTO Get(int id)
        {
            var data = DataAccessFactory.DestinationData().Get(id);
            return mapper.Map<DestinationDTO>(data);
        }

        // 🔹 Update
        public static DestinationDTO Update(DestinationDTO dto)
        {
            var entity = mapper.Map<Destination>(dto);
            var updated = DataAccessFactory.DestinationData().Update(entity);
            return mapper.Map<DestinationDTO>(updated);
        }

        // 🔹 Delete
        public static DestinationDTO Delete(int id)
        {
            var deleted = DataAccessFactory.DestinationData().Delete(id);
            return mapper.Map<DestinationDTO>(deleted);
        }

        // 🌍 Feature: Get Destinations by Country
        public static List<DestinationDTO> GetDestinationsByCountry(string country)
        {
            var data = DataAccessFactory.DestinationRead().GetByCountry(country);
            return mapper.Map<List<DestinationDTO>>(data);
        }

        // 💸 Feature: Find Cheapest Destination
        public static DestinationDTO GetCheapestDestination()
        {
            var all = DataAccessFactory.DestinationData().GetAll();
            if (all == null || all.Count == 0) return null;
            var cheapest = all.OrderBy(d => d.AverageCost).First();
            return mapper.Map<DestinationDTO>(cheapest);
        }
    }
}
