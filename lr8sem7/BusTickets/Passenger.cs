using System;

namespace BusTickets
{
    /// <summary>
    /// Пассажир. Первая часть partial-класса: поля и свойства.
    /// </summary>
    public partial class Passenger : Entity
    {
        protected string _fullName;
        protected string _phone;
        protected string _passportSeries;
        protected string _passportNumber;
        protected int _tripId;
        protected string _route;
        protected DateTime _tripDate;

        public Passenger()
        {
        }

        public Passenger(
            string fullName,
            string phone,
            string passportSeries,
            string passportNumber,
            int tripId,
            string route,
            DateTime tripDate)
            : this(Guid.NewGuid(), DateTime.Now, fullName, phone, passportSeries, passportNumber, tripId, route, tripDate)
        {
        }

        public Passenger(
            Guid id,
            DateTime createdAt,
            string fullName,
            string phone,
            string passportSeries,
            string passportNumber,
            int tripId,
            string route,
            DateTime tripDate)
            : base(id, createdAt)
        {
            _fullName = fullName;
            _phone = phone;
            _passportSeries = passportSeries;
            _passportNumber = passportNumber;
            _tripId = tripId;
            _route = route;
            _tripDate = tripDate;
        }

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        public string PassportSeries
        {
            get { return _passportSeries; }
            set { _passportSeries = value; }
        }

        public string PassportNumber
        {
            get { return _passportNumber; }
            set { _passportNumber = value; }
        }

        public int TripId
        {
            get { return _tripId; }
            set { _tripId = value; }
        }

        public string Route
        {
            get { return _route; }
            set { _route = value; }
        }

        public DateTime TripDate
        {
            get { return _tripDate; }
            set { _tripDate = value; }
        }
    }
}
