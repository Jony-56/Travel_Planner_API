using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.EF.Tables
{
    public class Traveler
    {
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Name { get; set; }

        [Required, MaxLength(160)]
        public string Email { get; set; }

        // Navigation
        public virtual ICollection<Trip> Trips { get; set; }
    }
}
