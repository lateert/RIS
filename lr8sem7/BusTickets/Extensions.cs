using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusTickets
{
    /// <summary>
    /// Методы расширения для коллекций и строк.
    /// </summary>
    public static class Extensions
    {
        public static IEnumerable<Trip> WithFreeSeats(this IEnumerable<Trip> trips)
        {
            return trips.Where(t => t.HasFreeSeat());
        }

        public static IEnumerable<Trip> ByRoute(this IEnumerable<Trip> trips, string route)
        {
            return trips.Where(t =>
                string.Equals(t.Route, route, StringComparison.OrdinalIgnoreCase));
        }

        public static IEnumerable<Trip> OnDate(this IEnumerable<Trip> trips, DateTime date)
        {
            return trips.Where(t => t.Date.Date == date.Date);
        }

        public static string ToReportLine(this Passenger passenger)
        {
            return string.Format(
                "{0};{1};{2};{3};{4:dd.MM.yyyy};{5:dd.MM.yyyy HH:mm}",
                passenger.FullName,
                passenger.Phone,
                passenger.Passport,
                passenger.Route,
                passenger.TripDate,
                passenger.CreatedAt);
        }

        public static string JoinLines(this IEnumerable<string> lines)
        {
            var builder = new StringBuilder();
            foreach (var line in lines)
            {
                builder.AppendLine(line);
            }

            return builder.ToString();
        }
    }
}
