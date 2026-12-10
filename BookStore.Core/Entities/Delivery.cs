
using System.Text.RegularExpressions;

namespace BookStore.Core.Entities
{
    public abstract class Delivery(string address, string phoneNumber, string email)
    {
        public string Address { get; protected set; } = address ?? "Пустой адрес";

        public string PhoneNumber { get; } =
            TryAddNumber(phoneNumber) is string number && number != string.Empty
                ? number
                : "+000(000)000-00-00";

        public string Email { get; } =
            TryAddEmail(email) is string mail && mail != string.Empty
                ? mail
                : "email@email.com";

        public bool IsPhoneValid { get; protected set; } =
            !string.IsNullOrEmpty(TryAddNumber(phoneNumber));

        public bool IsEmailValid { get; protected set; } =
            !string.IsNullOrEmpty(TryAddEmail(email));

        public bool IsAddressValid { get; protected set; }

        public bool IsValid =>
            IsPhoneValid && IsEmailValid && IsAddressValid;

        public decimal DeliveryCost => CalculateDeliveryCost();

        protected Delivery(string address, string phoneNumber, string email,
            bool isAddressValid) : this(address, phoneNumber, email)
        {
            IsAddressValid = isAddressValid;
        }

        public abstract decimal CalculateDeliveryCost();

        public static string TryAddNumber(string input)
        {
            if (Regex.IsMatch(input ?? string.Empty,
                @"^\+375\(0[\d]{2}\)[\d]{3}-[\d]{2}-[\d]{2}$") ||
                Regex.IsMatch(input ?? string.Empty,
                @"^8-\([\d]{3}\)-[\d]{3}-[\d]{2}-[\d]{2}$"))
                return input;

            return string.Empty;
        }

        public static string TryAddEmail(string input)
        {
            if (Regex.IsMatch(input ?? string.Empty,
                @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                return input;

            return string.Empty;
        }

        public override string ToString()
        {
            return $"Адрес: {Address}, Номер телефона: {PhoneNumber}, " +
                   $"Email: {Email}, Стоимость доставки: {DeliveryCost}";
        }
    }

    public class PickupDelivery(
        decimal cost,
        string address,
        string phoneNumber,
        string email)
        : Delivery(address, phoneNumber, email, true)
    {
        public override decimal CalculateDeliveryCost() => cost;
    }

    public class CourierDelivery(
        decimal cost,
        string address,
        string phoneNumber,
        string email)
        : Delivery(address, phoneNumber, email,
            IsMinsk(address))
    {
        public static bool IsMinsk(string address) =>
            !string.IsNullOrWhiteSpace(address) &&
            address.Contains("Минск", StringComparison.OrdinalIgnoreCase);

        public override decimal CalculateDeliveryCost() => cost;
    }

    public class PostDelivery(
        decimal cost1,
        decimal cost2,
        string address,
        string postIndex,
        string phoneNumber,
        string email,
        int booksCount)
        : Delivery(address, phoneNumber, email,
            IsPostIndexValid(postIndex))
    {
        public string PostIndex { get; } =
            TryAddPostIndex(postIndex);

        public static string TryAddPostIndex(string input)
        {
            if (Regex.IsMatch(input ?? string.Empty, @"^\d{6}$"))
                return input;

            return "000000";
        }

        public static bool IsPostIndexValid(string input)
        {
            return Regex.IsMatch(input ?? string.Empty, @"^\d{6}$");
        }

        public override decimal CalculateDeliveryCost() =>
            cost1 + cost2 * booksCount;
    }
}
