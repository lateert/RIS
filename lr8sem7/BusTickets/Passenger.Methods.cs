using System;
using System.Text.RegularExpressions;

namespace BusTickets
{
    /// <summary>
    /// Вторая часть partial-класса Passenger: константы, поля, статика и методы.
    /// </summary>
    public partial class Passenger
    {
        public const string DefaultCountry = "BY";
        public const int MinNameLength = 5;

        public static readonly Regex PhonePattern =
            new Regex(@"^\+?\d{10,13}$", RegexOptions.Compiled);

        public static readonly Regex PassportSeriesPattern =
            new Regex(@"^[A-Za-zА-Яа-я]{2}$", RegexOptions.Compiled);

        public static readonly Regex PassportNumberPattern =
            new Regex(@"^\d{7}$", RegexOptions.Compiled);

        private static int _registeredCount;

        public static int RegisteredCount
        {
            get { return _registeredCount; }
        }

        public static void ResetCounter()
        {
            _registeredCount = 0;
        }

        public static void IncrementCounter()
        {
            _registeredCount++;
        }

        public static void DecrementCounter()
        {
            if (_registeredCount > 0)
                _registeredCount--;
        }

        public string Passport
        {
            get { return string.Format("{0} {1}", PassportSeries, PassportNumber); }
        }

        public override string Describe()
        {
            return string.Format(
                "{0} | тел. {1} | паспорт {2} | рейс {3} ({4:dd.MM.yyyy})",
                FullName,
                Phone,
                Passport,
                Route,
                TripDate);
        }

        public override bool IsValid()
        {
            return base.IsValid()
                && !string.IsNullOrWhiteSpace(FullName)
                && FullName.Trim().Length >= MinNameLength
                && PhonePattern.IsMatch(NormalizePhone(Phone))
                && PassportSeriesPattern.IsMatch(PassportSeries ?? string.Empty)
                && PassportNumberPattern.IsMatch(PassportNumber ?? string.Empty)
                && TripId > 0
                && !string.IsNullOrWhiteSpace(Route);
        }

        public string ValidateMessage()
        {
            if (string.IsNullOrWhiteSpace(FullName) || FullName.Trim().Length < MinNameLength)
                return "ФИО должно содержать не меньше 5 символов.";

            if (!PhonePattern.IsMatch(NormalizePhone(Phone)))
                return "Телефон: 10–13 цифр, допускается знак + в начале.";

            if (!PassportSeriesPattern.IsMatch(PassportSeries ?? string.Empty))
                return "Серия паспорта: ровно 2 буквы.";

            if (!PassportNumberPattern.IsMatch(PassportNumber ?? string.Empty))
                return "Номер паспорта: ровно 7 цифр.";

            return null;
        }

        public static string NormalizePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return string.Empty;

            return phone.Replace(" ", string.Empty)
                .Replace("-", string.Empty)
                .Replace("(", string.Empty)
                .Replace(")", string.Empty);
        }
    }
}
