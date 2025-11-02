using AutoMapper;
using BLL.DTOs;
using BLL.Helpers;
using DAL;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class TripServices
    {
        private static Mapper mapper = MapperConfig.GetMapper();

        // 🔹 Create
        public static TripDTO Create(TripDTO dto)
        {
            var entity = mapper.Map<Trip>(dto);
            var created = DataAccessFactory.TripData().Create(entity);
            return mapper.Map<TripDTO>(created);
        }

        // 🔹 Read All
        public static List<TripDTO> GetAll()
        {
            var data = DataAccessFactory.TripData().GetAll();
            return mapper.Map<List<TripDTO>>(data);
        }

        // 🔹 Read by ID
        public static TripDTO Get(int id)
        {
            var data = DataAccessFactory.TripData().Get(id);
            return mapper.Map<TripDTO>(data);
        }

        // 🔹 Update
        public static TripDTO Update(TripDTO dto)
        {
            var entity = mapper.Map<Trip>(dto);
            var updated = DataAccessFactory.TripData().Update(entity);
            return mapper.Map<TripDTO>(updated);
        }

        // 🔹 Delete
        public static TripDTO Delete(int id)
        {
            var deleted = DataAccessFactory.TripData().Delete(id);
            return mapper.Map<TripDTO>(deleted);
        }

        // 🧮 Feature: Trip Duration
        public static int GetTripDuration(int id)
        {
            var trip = DataAccessFactory.TripData().Get(id);
            if (trip == null) return 0;
            return (trip.EndDate - trip.StartDate).Days;
        }

        // 💰 Feature: Total Trip Cost
        public static decimal GetTripTotalCost(int id)
        {
            var bookings = DataAccessFactory.TripRead().GetBookingsByTrip(id);
            var expenses = DataAccessFactory.TripRead().GetExpensesByTrip(id);
            return bookings.Sum(b => b.Cost) + expenses.Sum(e => e.Amount);
        }

        // 🗺️ Feature: Trip Destinations
        public static List<DestinationDTO> GetTripDestinations(int id)
        {
            var data = DataAccessFactory.TripRead().GetDestinationsByTrip(id);
            return mapper.Map<List<DestinationDTO>>(data);
        }

        // 🧾 Feature: Trip Summary
        public static string GetTripSummary(int id)
        {
            var trip = DataAccessFactory.TripData().Get(id);
            if (trip == null) return "Trip not found.";
            int days = GetTripDuration(id);
            decimal total = GetTripTotalCost(id);
            return $"Trip '{trip.TripName}' lasts {days} days with total estimated cost of {total:C}.";
        }
    }
}
