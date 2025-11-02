using System.Collections.Generic;

namespace BLL.DTOs
{
    public class TravelerDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public List<TripDTO> Trips { get; set; }
    }
}
