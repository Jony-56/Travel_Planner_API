using System;

namespace BLL.DTOs
{
    public class ExpenseDTO
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
}
