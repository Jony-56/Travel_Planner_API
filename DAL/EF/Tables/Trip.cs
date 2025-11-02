using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.EF.Tables
{
    public class Trip
    {
        public int Id { get; set; }

        public int TravelerId { get; set; }
        

        public string TripName { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Navigation
        [ForeignKey("TravelerId")]
        public virtual Traveler Traveler { get; set; }
        public virtual ICollection<Destination> Destinations { get; set; }
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<ExpenseLog> Expenses { get; set; }
    }
}
