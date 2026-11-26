using System;

namespace BusTickets
{
    /// <summary>
    /// Рейс автобуса на конкретную дату.
    /// </summary>
    public class Trip : Entity
    {
        public int TripId { get; set; }
        public string BusNumber { get; set; }
        public string Route { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Departure { get; set; }
        public int SeatsTotal { get; set; }
        public int SeatsFree { get; set; }
        public decimal Price { get; set; }

        public override string Describe()
        {
            return string.Format(
                "#{0} | {1} | автобус {2} | {3:dd.MM.yyyy} {4:hh\\:mm} | свободно {5}/{6} | {7:0.00} руб.",
                TripId,
                Route,
                BusNumber,
                Date,
                Departure,
                SeatsFree,
                SeatsTotal,
                Price);
        }

        public override bool IsValid()
        {
            return base.IsValid()
                && TripId > 0
                && !string.IsNullOrWhiteSpace(Route)
                && SeatsTotal > 0
                && SeatsFree >= 0
                && SeatsFree <= SeatsTotal
                && Price > 0;
        }

        public bool HasFreeSeat()
        {
            return SeatsFree > 0;
        }

        public bool TakeSeat()
        {
            if (SeatsFree <= 0)
                return false;

            SeatsFree--;
            return true;
        }

        public bool ReleaseSeat()
        {
            if (SeatsFree >= SeatsTotal)
                return false;

            SeatsFree++;
            return true;
        }
    }
}
