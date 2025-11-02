using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;

namespace BLL.Helpers
{
    public class MapperConfig
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Traveler, TravelerDTO>().ReverseMap();
                cfg.CreateMap<Destination, DestinationDTO>().ReverseMap();
                cfg.CreateMap<Trip, TripDTO>().ReverseMap();
                cfg.CreateMap<Booking, BookingDTO>().ReverseMap();
                cfg.CreateMap<ExpenseLog, ExpenseDTO>().ReverseMap();
            });
            return new Mapper(config);
        }
    }
}
