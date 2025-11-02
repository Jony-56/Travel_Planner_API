using AutoMapper;
using BLL.DTOs;
using BLL.Helpers;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class TravelerServices
    {
        private static Mapper mapper = MapperConfig.GetMapper();

        // 🔹 Create
        public static TravelerDTO Create(TravelerDTO dto)
        {
            var entity = mapper.Map<Traveler>(dto);
            var result = DataAccessFactory.TravelerData().Create(entity);
            return mapper.Map<TravelerDTO>(result);
        }

        // 🔹 Read All
        public static List<TravelerDTO> GetAll()
        {
            var data = DataAccessFactory.TravelerData().GetAll();
            return mapper.Map<List<TravelerDTO>>(data);
        }

        // 🔹 Read by ID
        public static TravelerDTO Get(int id)
        {
            var data = DataAccessFactory.TravelerData().Get(id);
            return mapper.Map<TravelerDTO>(data);
        }

        // 🔹 Update
        public static TravelerDTO Update(TravelerDTO dto)
        {
            var entity = mapper.Map<Traveler>(dto);
            var updated = DataAccessFactory.TravelerData().Update(entity);
            return mapper.Map<TravelerDTO>(updated);
        }

        // 🔹 Delete
        public static TravelerDTO Delete(int id)
        {
            var deleted = DataAccessFactory.TravelerData().Delete(id);
            return mapper.Map<TravelerDTO>(deleted);
        }

        // 🧭 Feature: Get all trips by a traveler
        public static List<TripDTO> GetTravelerTrips(int travelerId)
        {
            var trips = DataAccessFactory.TravelerRead().GetTripsByTraveler(travelerId);
            return mapper.Map<List<TripDTO>>(trips);
        }
    }
}
