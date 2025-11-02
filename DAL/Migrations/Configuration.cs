using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using DAL.EF.Tables;

namespace DAL.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<DAL.EF.TravelContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(DAL.EF.TravelContext context)
        {
            // ---- Travelers ----
            var traveler1 = new Traveler { Name = "John Doe", Email = "john@example.com" };
            var traveler2 = new Traveler { Name = "Emma Smith", Email = "emma@example.com" };
            var traveler3 = new Traveler { Name = "Michael Brown", Email = "michael@example.com" };
            var traveler4 = new Traveler { Name = "Sophia Lee", Email = "sophia@example.com" };
            var traveler5 = new Traveler { Name = "Liam Wilson", Email = "liam@example.com" };

            context.Travelers.AddOrUpdate(
                t => t.Email,
                traveler1, traveler2, traveler3, traveler4, traveler5
            );
            context.SaveChanges();

            // ---- Destinations ----
            var paris = new Destination { Name = "Paris", Country = "France", AverageCost = 1200m, Weather = "Mild" };
            var tokyo = new Destination { Name = "Tokyo", Country = "Japan", AverageCost = 1500m, Weather = "Humid" };
            var sydney = new Destination { Name = "Sydney", Country = "Australia", AverageCost = 1400m, Weather = "Sunny" };
            var newYork = new Destination { Name = "New York", Country = "USA", AverageCost = 1300m, Weather = "Cold" };
            var rome = new Destination { Name = "Rome", Country = "Italy", AverageCost = 1100m, Weather = "Warm" };
            var dubai = new Destination { Name = "Dubai", Country = "UAE", AverageCost = 1600m, Weather = "Hot" };

            context.Destinations.AddOrUpdate(
                d => d.Name,
                paris, tokyo, sydney, newYork, rome, dubai
            );
            context.SaveChanges();

            // ---- Trips ----
            var trip1 = new Trip
            {
                TripName = "European Adventure",
                TravelerId = traveler1.Id,
                StartDate = new DateTime(2025, 5, 1),
                EndDate = new DateTime(2025, 5, 15),
                Destinations = new List<Destination> { paris, rome }
            };

            var trip2 = new Trip
            {
                TripName = "Asia Explorer",
                TravelerId = traveler2.Id,
                StartDate = new DateTime(2025, 7, 10),
                EndDate = new DateTime(2025, 7, 25),
                Destinations = new List<Destination> { tokyo, dubai }
            };

            var trip3 = new Trip
            {
                TripName = "Down Under Vacation",
                TravelerId = traveler3.Id,
                StartDate = new DateTime(2025, 9, 1),
                EndDate = new DateTime(2025, 9, 12),
                Destinations = new List<Destination> { sydney }
            };

            var trip4 = new Trip
            {
                TripName = "City Lights Getaway",
                TravelerId = traveler4.Id,
                StartDate = new DateTime(2025, 11, 10),
                EndDate = new DateTime(2025, 11, 20),
                Destinations = new List<Destination> { newYork }
            };

            var trip5 = new Trip
            {
                TripName = "Romantic Escape",
                TravelerId = traveler5.Id,
                StartDate = new DateTime(2025, 2, 14),
                EndDate = new DateTime(2025, 2, 21),
                Destinations = new List<Destination> { rome, paris }
            };

            context.Trips.AddOrUpdate(
                t => t.TripName,
                trip1, trip2, trip3, trip4, trip5
            );
            context.SaveChanges();

            // ---- Bookings ----
            var booking1 = new Booking { Type = "Hotel", Details = "Hilton Paris", Cost = 800m, TripId = trip1.Id };
            var booking2 = new Booking { Type = "Flight", Details = "Tokyo Airlines", Cost = 950m, TripId = trip2.Id };
            var booking3 = new Booking { Type = "Hotel", Details = "Sydney Grand", Cost = 700m, TripId = trip3.Id };
            var booking4 = new Booking { Type = "Flight", Details = "Delta Airlines - NYC", Cost = 850m, TripId = trip4.Id };
            var booking5 = new Booking { Type = "Hotel", Details = "Rome Palace Hotel", Cost = 900m, TripId = trip5.Id };
            var booking6 = new Booking { Type = "Tour", Details = "Desert Safari Dubai", Cost = 300m, TripId = trip2.Id };

            context.Bookings.AddOrUpdate(
                b => b.Details,
                booking1, booking2, booking3, booking4, booking5, booking6
            );
            context.SaveChanges();

            // ---- Expense Logs ----
            var expense1 = new ExpenseLog { TripId = trip1.Id, Category = "Food", Amount = 200m, Date = new DateTime(2025, 5, 5) };
            var expense2 = new ExpenseLog { TripId = trip2.Id, Category = "Transport", Amount = 150m, Date = new DateTime(2025, 7, 15) };
            var expense3 = new ExpenseLog { TripId = trip3.Id, Category = "Activities", Amount = 300m, Date = new DateTime(2025, 9, 5) };
            var expense4 = new ExpenseLog { TripId = trip4.Id, Category = "Shopping", Amount = 250m, Date = new DateTime(2025, 11, 15) };
            var expense5 = new ExpenseLog { TripId = trip5.Id, Category = "Dining", Amount = 180m, Date = new DateTime(2025, 2, 16) };
            var expense6 = new ExpenseLog { TripId = trip2.Id, Category = "Entertainment", Amount = 120m, Date = new DateTime(2025, 7, 20) };
            var expense7 = new ExpenseLog { TripId = trip1.Id, Category = "Transport", Amount = 100m, Date = new DateTime(2025, 5, 10) };

            context.ExpenseLogs.AddOrUpdate(
                e => new { e.TripId, e.Category },
                expense1, expense2, expense3, expense4, expense5, expense6, expense7
            );

            context.SaveChanges();
        }

    }
}
