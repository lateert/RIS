using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace BusTickets
{
    /// <summary>
    /// Делегат уведомления о событии продажи или отмены билета.
    /// </summary>
    public delegate void TicketChangedHandler(string message);

    /// <summary>
    /// Чтение и запись XML, работа с коллекциями пассажиров и рейсов.
    /// </summary>
    public class TicketService
    {
        private readonly string _xmlPath;
        private readonly string _passengersPath;
        private readonly List<Trip> _trips = new List<Trip>();
        private readonly List<Passenger> _passengers = new List<Passenger>();

        public event TicketChangedHandler TicketChanged;

        public TicketService(string xmlPath, string passengersPath)
        {
            _xmlPath = xmlPath;
            _passengersPath = passengersPath;
        }

        public IReadOnlyList<Trip> Trips
        {
            get { return _trips; }
        }

        public IReadOnlyList<Passenger> Passengers
        {
            get { return _passengers; }
        }

        public void Load()
        {
            LoadTripsFromXml();
            LoadPassengersFromXml();
            Passenger.ResetCounter();
            foreach (var passenger in _passengers)
                Passenger.IncrementCounter();
        }

        public void LoadTripsFromXml()
        {
            _trips.Clear();

            XDocument document = XDocument.Load(_xmlPath);
            IEnumerable<Trip> query =
                from bus in document.Root.Elements("Bus")
                from trip in bus.Elements("Trip")
                select new Trip
                {
                    TripId = (int)trip.Attribute("id"),
                    BusNumber = (string)bus.Attribute("number"),
                    Route = (string)bus.Attribute("route"),
                    Date = DateTime.ParseExact(
                        (string)trip.Attribute("date"),
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture),
                    Departure = TimeSpan.Parse((string)trip.Attribute("time"), CultureInfo.InvariantCulture),
                    SeatsTotal = (int)trip.Attribute("seats"),
                    SeatsFree = (int)trip.Attribute("free"),
                    Price = decimal.Parse((string)trip.Attribute("price"), CultureInfo.InvariantCulture)
                };

            _trips.AddRange(query);
        }

        public void LoadPassengersFromXml()
        {
            _passengers.Clear();

            XDocument document = XDocument.Load(_xmlPath);
            XElement root = document.Root.Element("Passengers");
            if (root == null)
                return;

            IEnumerable<Passenger> query =
                from node in root.Elements("Passenger")
                select new Passenger(
                    Guid.Parse((string)node.Attribute("id")),
                    DateTime.ParseExact(
                        (string)node.Attribute("created"),
                        "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture),
                    (string)node.Element("FullName"),
                    (string)node.Element("Phone"),
                    (string)node.Element("PassportSeries"),
                    (string)node.Element("PassportNumber"),
                    (int)node.Element("TripId"),
                    (string)node.Element("Route"),
                    DateTime.ParseExact(
                        (string)node.Element("TripDate"),
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture));

            _passengers.AddRange(query);
        }

        public void SaveTripsAndPassengers()
        {
            XDocument document = XDocument.Load(_xmlPath);
            XElement busesRoot = document.Root;

            foreach (XElement bus in busesRoot.Elements("Bus"))
            {
                string busNumber = (string)bus.Attribute("number");
                foreach (XElement tripNode in bus.Elements("Trip"))
                {
                    int tripId = (int)tripNode.Attribute("id");
                    Trip trip = _trips.FirstOrDefault(t => t.TripId == tripId && t.BusNumber == busNumber);
                    if (trip != null)
                        tripNode.SetAttributeValue("free", trip.SeatsFree);
                }
            }

            XElement passengersNode = busesRoot.Element("Passengers");
            if (passengersNode == null)
            {
                passengersNode = new XElement("Passengers");
                busesRoot.Add(passengersNode);
            }
            else
            {
                passengersNode.RemoveAll();
            }

            foreach (Passenger passenger in _passengers)
            {
                passengersNode.Add(
                    new XElement("Passenger",
                        new XAttribute("id", passenger.Id),
                        new XAttribute("created", passenger.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
                        new XElement("FullName", passenger.FullName),
                        new XElement("Phone", passenger.Phone),
                        new XElement("PassportSeries", passenger.PassportSeries),
                        new XElement("PassportNumber", passenger.PassportNumber),
                        new XElement("TripId", passenger.TripId),
                        new XElement("Route", passenger.Route),
                        new XElement("TripDate", passenger.TripDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
            }

            document.Save(_xmlPath);
        }

        public IEnumerable<string> GetRoutes()
        {
            return _trips
                .Select(t => t.Route)
                .Distinct()
                .OrderBy(r => r);
        }

        public IEnumerable<Trip> GetAvailableTrips(string route)
        {
            return _trips
                .ByRoute(route)
                .WithFreeSeats()
                .OrderBy(t => t.Date)
                .ThenBy(t => t.Departure);
        }

        public bool Register(Passenger passenger, out string error)
        {
            error = passenger.ValidateMessage();
            if (error != null)
                return false;

            Trip trip = _trips.FirstOrDefault(t => t.TripId == passenger.TripId);
            if (trip == null)
            {
                error = "Рейс не найден.";
                return false;
            }

            if (!trip.HasFreeSeat())
            {
                error = "На выбранном рейсе нет свободных мест.";
                return false;
            }

            bool alreadyBooked = _passengers.Any(p =>
                string.Equals(p.PassportSeries, passenger.PassportSeries, StringComparison.OrdinalIgnoreCase)
                && p.PassportNumber == passenger.PassportNumber
                && p.TripId == passenger.TripId);

            if (alreadyBooked)
            {
                error = "Пассажир с таким паспортом уже зарегистрирован на этот рейс.";
                return false;
            }

            trip.TakeSeat();
            _passengers.Add(passenger);
            Passenger.IncrementCounter();
            SaveTripsAndPassengers();
            ExportPassengersReport();

            RaiseTicketChanged(string.Format(
                "Зарегистрирован: {0} на рейс {1} ({2:dd.MM.yyyy}).",
                passenger.FullName,
                passenger.Route,
                passenger.TripDate));

            return true;
        }

        public bool Cancel(string passportSeries, string passportNumber, int tripId, out string error)
        {
            error = null;
            Passenger passenger = _passengers.FirstOrDefault(p =>
                string.Equals(p.PassportSeries, passportSeries, StringComparison.OrdinalIgnoreCase)
                && p.PassportNumber == passportNumber
                && p.TripId == tripId);

            if (passenger == null)
            {
                error = "Регистрация не найдена.";
                return false;
            }

            Trip trip = _trips.FirstOrDefault(t => t.TripId == tripId);
            if (trip != null)
                trip.ReleaseSeat();

            _passengers.Remove(passenger);
            Passenger.DecrementCounter();
            SaveTripsAndPassengers();
            ExportPassengersReport();

            RaiseTicketChanged(string.Format(
                "Отменена регистрация: {0} ({1}).",
                passenger.FullName,
                passenger.Passport));

            return true;
        }

        /// <summary>
        /// Запись данных из коллекции в текстовый файл через LINQ to Objects.
        /// </summary>
        public string ExportPassengersReport()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_passengersPath));

            IEnumerable<string> lines =
                from p in _passengers
                orderby p.TripDate, p.Route, p.FullName
                select p.ToReportLine();

            string header = "ФИО;Телефон;Паспорт;Маршрут;Дата рейса;Время регистрации";
            File.WriteAllText(
                _passengersPath,
                header + Environment.NewLine + lines.JoinLines());

            return _passengersPath;
        }

        private void RaiseTicketChanged(string message)
        {
            TicketChangedHandler handler = TicketChanged;
            if (handler != null)
                handler(message);
        }
    }
}
