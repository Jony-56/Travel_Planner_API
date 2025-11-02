using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.EF.Tables
{
    public class Destination
    {
        public int Id { get; set; }

        [Required, MaxLength(160)]
        public string Name { get; set; }

        [MaxLength(120)]
        public string Country { get; set; }

        // average baseline cost to visit (for BLL to use)
        public decimal AverageCost { get; set; }

        [MaxLength(60)]
        public string Weather { get; set; }

        // Navigation (many-to-many with Trip by EF6 convention)
        public virtual ICollection<Trip> Trips { get; set; }
    }
}
