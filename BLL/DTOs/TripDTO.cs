using System;
using System.Collections.Generic;

namespace BLL.DTOs
{
    public class TripDTO
    {
        public int Id { get; set; }
        public int TravelerId { get; set; }
        public string TripName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<DestinationDTO> Destinations { get; set; }
        public List<BookingDTO> Bookings { get; set; }
        public List<ExpenseDTO> Expenses { get; set; }
    }
}
