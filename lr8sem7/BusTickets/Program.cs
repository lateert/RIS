using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BusTickets
{
    internal static class Program
    {
        private static TicketService _service;
        private static string _dataPath;
        private static string _reportPath;

        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _dataPath = Path.Combine(baseDir, "Data", "buses.xml");
            _reportPath = Path.Combine(baseDir, "Reports", "passengers.txt");

            if (!File.Exists(_dataPath))
            {
                Console.WriteLine("Не найден файл данных: " + _dataPath);
                Console.WriteLine("Нажмите Enter для выхода.");
                Console.ReadLine();
                return;
            }

            _service = new TicketService(_dataPath, _reportPath);
            _service.TicketChanged += OnTicketChanged;
            _service.Load();
            _service.ExportPassengersReport();

            bool exit = false;
            while (!exit)
            {
                PrintMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowRoutesAndTrips();
                        break;
                    case "2":
                        RegisterPassenger();
                        break;
                    case "3":
                        CancelRegistration();
                        break;
                    case "4":
                        ShowPassengers();
                        break;
                    case "5":
                        ShowReportFile();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine();
                    Console.WriteLine("Нажмите Enter для продолжения...");
                    Console.ReadLine();
                }
            }
        }

        private static void OnTicketChanged(string message)
        {
            Console.WriteLine();
            Console.WriteLine("[событие] " + message);
        }

        private static void PrintMenu()
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
            }

            Console.WriteLine("=== Продажа билетов на автобус ===");
            Console.WriteLine("Зарегистрировано пассажиров: " + Passenger.RegisteredCount);
            Console.WriteLine();
            Console.WriteLine("1. Показать маршруты и свободные места");
            Console.WriteLine("2. Зарегистрировать пассажира");
            Console.WriteLine("3. Отменить регистрацию");
            Console.WriteLine("4. Показать зарегистрированных пассажиров");
            Console.WriteLine("5. Открыть текстовый отчет");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");
        }

        private static void ShowRoutesAndTrips()
        {
            Console.WriteLine("Доступные маршруты:");
            List<string> routes = _service.GetRoutes().ToList();
            for (int i = 0; i < routes.Count; i++)
                Console.WriteLine("  {0}. {1}", i + 1, routes[i]);

            Console.WriteLine();
            Console.WriteLine("Все рейсы со свободными местами:");
            foreach (Trip trip in _service.Trips.WithFreeSeats().OrderBy(t => t.Route).ThenBy(t => t.Date))
                trip.Print();
        }

        private static void RegisterPassenger()
        {
            List<string> routes = _service.GetRoutes().ToList();
            if (routes.Count == 0)
            {
                Console.WriteLine("Маршруты не найдены.");
                return;
            }

            Console.WriteLine("Выберите маршрут:");
            for (int i = 0; i < routes.Count; i++)
                Console.WriteLine("  {0}. {1}", i + 1, routes[i]);

            Console.Write("Номер маршрута: ");
            int routeIndex;
            if (!int.TryParse(Console.ReadLine(), out routeIndex) || routeIndex < 1 || routeIndex > routes.Count)
            {
                Console.WriteLine("Неверный номер маршрута.");
                return;
            }

            string route = routes[routeIndex - 1];
            List<Trip> trips = _service.GetAvailableTrips(route).ToList();
            if (trips.Count == 0)
            {
                Console.WriteLine("На маршруте нет рейсов со свободными местами.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Доступные даты:");
            for (int i = 0; i < trips.Count; i++)
                Console.WriteLine("  {0}. {1}", i + 1, trips[i].Describe());

            Console.Write("Номер рейса: ");
            int tripIndex;
            if (!int.TryParse(Console.ReadLine(), out tripIndex) || tripIndex < 1 || tripIndex > trips.Count)
            {
                Console.WriteLine("Неверный номер рейса.");
                return;
            }

            Trip selected = trips[tripIndex - 1];

            Console.Write("ФИО: ");
            string fullName = Console.ReadLine();
            Console.Write("Телефон (+375..., 10–13 цифр): ");
            string phone = Passenger.NormalizePhone(Console.ReadLine());
            Console.Write("Серия паспорта (2 буквы): ");
            string series = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
            Console.Write("Номер паспорта (7 цифр): ");
            string number = (Console.ReadLine() ?? string.Empty).Trim();

            Passenger passenger = new Passenger(
                fullName,
                phone,
                series,
                number,
                selected.TripId,
                selected.Route,
                selected.Date);

            string error;
            if (!_service.Register(passenger, out error))
            {
                Console.WriteLine("Ошибка: " + error);
                return;
            }

            Console.WriteLine("Регистрация выполнена.");
            Console.WriteLine(passenger.Describe());
            Console.WriteLine("Цена билета: {0:0.00} руб.", selected.Price);
        }

        private static void CancelRegistration()
        {
            if (_service.Passengers.Count == 0)
            {
                Console.WriteLine("Список пассажиров пуст.");
                return;
            }

            Console.WriteLine("Зарегистрированные пассажиры:");
            foreach (Passenger passenger in _service.Passengers.OrderBy(p => p.FullName))
            {
                Console.WriteLine(
                    "  id рейса {0}: {1}",
                    passenger.TripId,
                    passenger.Describe());
            }

            Console.Write("Серия паспорта: ");
            string series = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
            Console.Write("Номер паспорта: ");
            string number = (Console.ReadLine() ?? string.Empty).Trim();
            Console.Write("ID рейса: ");
            int tripId;
            if (!int.TryParse(Console.ReadLine(), out tripId))
            {
                Console.WriteLine("Неверный ID рейса.");
                return;
            }

            string error;
            if (!_service.Cancel(series, number, tripId, out error))
            {
                Console.WriteLine("Ошибка: " + error);
                return;
            }

            Console.WriteLine("Регистрация отменена, место освобождено.");
        }

        private static void ShowPassengers()
        {
            if (_service.Passengers.Count == 0)
            {
                Console.WriteLine("Зарегистрированных пассажиров нет.");
                return;
            }

            IEnumerable<Passenger> ordered =
                from p in _service.Passengers
                orderby p.TripDate, p.FullName
                select p;

            foreach (Passenger passenger in ordered)
                Console.WriteLine(passenger.Describe());
        }

        private static void ShowReportFile()
        {
            string path = _service.ExportPassengersReport();
            Console.WriteLine("Текстовый отчет: " + path);
            Console.WriteLine();
            Console.WriteLine(File.ReadAllText(path));
        }
    }
}
