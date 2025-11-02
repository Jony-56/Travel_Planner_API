using AutoMapper;
using BLL.DTOs;
using BLL.Helpers;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class BookingServices
    {
        private static Mapper mapper = MapperConfig.GetMapper();

        // 🔹 Create
        public static BookingDTO Create(BookingDTO dto)
        {
            var entity = mapper.Map<Booking>(dto);
            var created = DataAccessFactory.BookingData().Create(entity);
            return mapper.Map<BookingDTO>(created);
        }

        // 🔹 Read All
        public static List<BookingDTO> GetAll()
        {
            var data = DataAccessFactory.BookingData().GetAll();
            return mapper.Map<List<BookingDTO>>(data);
        }

        // 🔹 Read by ID
        public static BookingDTO Get(int id)
        {
            var data = DataAccessFactory.BookingData().Get(id);
            return mapper.Map<BookingDTO>(data);
        }

        // 🔹 Update
        public static BookingDTO Update(BookingDTO dto)
        {
            var entity = mapper.Map<Booking>(dto);
            var updated = DataAccessFactory.BookingData().Update(entity);
            return mapper.Map<BookingDTO>(updated);
        }

        // 🔹 Delete
        public static BookingDTO Delete(int id)
        {
            var deleted = DataAccessFactory.BookingData().Delete(id);
            return mapper.Map<BookingDTO>(deleted);
        }

        // ✈️ Feature: Get all bookings by trip
        public static List<BookingDTO> GetByTrip(int tripId)
        {
            var data = DataAccessFactory.BookingRead().GetByTrip(tripId);
            return mapper.Map<List<BookingDTO>>(data);
        }
    }
}
