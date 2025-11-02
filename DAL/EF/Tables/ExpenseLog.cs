using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.EF.Tables
{
    public class ExpenseLog
    {
        public int Id { get; set; }

        public int TripId { get; set; }
       

        [Required, MaxLength(60)]
        public string Category { get; set; } // Food, Transport, Activities...

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        [ForeignKey("TripId")]
        public virtual Trip Trip { get; set; }
    }
}
