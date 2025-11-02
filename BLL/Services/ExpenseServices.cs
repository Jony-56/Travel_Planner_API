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
    public class ExpenseServices
    {
        private static Mapper mapper = MapperConfig.GetMapper();

        // 🔹 Create
        public static ExpenseDTO Create(ExpenseDTO dto)
        {
            var entity = mapper.Map<ExpenseLog>(dto);
            var created = DataAccessFactory.ExpenseData().Create(entity);
            return mapper.Map<ExpenseDTO>(created);
        }

        // 🔹 Read All
        public static List<ExpenseDTO> GetAll()
        {
            var data = DataAccessFactory.ExpenseData().GetAll();
            return mapper.Map<List<ExpenseDTO>>(data);
        }

        // 🔹 Read by ID
        public static ExpenseDTO Get(int id)
        {
            var data = DataAccessFactory.ExpenseData().Get(id);
            return mapper.Map<ExpenseDTO>(data);
        }

        // 🔹 Update
        public static ExpenseDTO Update(ExpenseDTO dto)
        {
            var entity = mapper.Map<ExpenseLog>(dto);
            var updated = DataAccessFactory.ExpenseData().Update(entity);
            return mapper.Map<ExpenseDTO>(updated);
        }

        // 🔹 Delete
        public static ExpenseDTO Delete(int id)
        {
            var deleted = DataAccessFactory.ExpenseData().Delete(id);
            return mapper.Map<ExpenseDTO>(deleted);
        }

        // 🧾 Feature: Get all expenses by trip
        public static List<ExpenseDTO> GetByTrip(int tripId)
        {
            var data = DataAccessFactory.ExpenseRead().GetByTrip(tripId);
            return mapper.Map<List<ExpenseDTO>>(data);
        }

        // 💸 Feature: Total expenses for trip
        public static decimal GetTotalExpenses(int tripId)
        {
            var data = DataAccessFactory.ExpenseRead().GetByTrip(tripId);
            return data.Sum(e => e.Amount);
        }

        // 📅 Feature: Expenses by date range
        public static List<ExpenseDTO> GetByTripAndDateRange(int tripId, DateTime start, DateTime end)
        {
            var data = DataAccessFactory.ExpenseRead().GetByTripAndDateRange(tripId, start, end);
            return mapper.Map<List<ExpenseDTO>>(data);
        }
    }
}
