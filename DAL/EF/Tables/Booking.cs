using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.EF.Tables
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        public string Type { get; set; }  // "Hotel" or "Flight"
        public string Details { get; set; }
        public decimal Cost { get; set; }

        // ✅ Foreign Key Property
        public int TripId { get; set; }

        // ✅ Navigation Property (link to Trip)
        [ForeignKey("TripId")]
        public virtual Trip Trip { get; set; }
    }
}
