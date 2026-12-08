using System.Text.RegularExpressions;

namespace BookStore.Core.Entities
{
    public abstract class Delivery(string address, string phoneNumber, string email)
    {
        private string Address { get; set; } = address ?? "Пустой адрес";
        public string PhoneNumber { get; } = phoneNumber ?? "+000(000)000-00-00";
        private string Email { get; set; } = email ?? "email@email.com";
        public decimal DeliveryCost => CalculateDeliveryCost();
        public abstract decimal CalculateDeliveryCost();
        public static string TryAddNumber(string input)
        {
            if (Regex.IsMatch(input, @"^\+375\(0[\d]{2}\)[\d]{3}-[\d]{2}-[\d]{2}$") ||
                Regex.IsMatch(input, @"^8-\([\d]{3}\)-[\d]{3}-[\d]{2}-[\d]{2}$"))
            {
                return input;
            }
            else
            {
                return string.Empty;
            }
        }

        public static string TryAddEmail(string input)
        {
            if (Regex.IsMatch(input, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
            {
                return input;
            }
            else
            {
                return string.Empty;
            }
        }
        
        public override string ToString()
        {
            return $"Адрес: {Address}, Номер телефона: {PhoneNumber}, Email: {Email}, Стоимость доставки: {DeliveryCost}";
        }
    }

    public class PickupDelivery(decimal cost, string address, string phoneNumber, string email)
        : Delivery(address, phoneNumber, email)
    {
        public override decimal CalculateDeliveryCost() => cost;
    }
    public class CourierDelivery(decimal cost, string address, string phoneNumber, string email)
        : Delivery(address, phoneNumber, email)
    {
        public static bool IsMinsk(string address) => address.Contains("Минск", StringComparison.OrdinalIgnoreCase);
        public override decimal CalculateDeliveryCost() => cost;
    }
    public class PostDelivery(decimal cost1, decimal cost2, string address, string postIndex, string phoneNumber, string email, int booksCount)
        : Delivery(address, phoneNumber, email)
    {
        public string PostIndex = postIndex;
        public static string TryAddPostIndex(string input)
        {
            if (Regex.IsMatch(input.ToString(), @"^\d{6}$"))
            {
                return input;
            }
            else
            {
                return "000000";
            }
        }
        public override decimal CalculateDeliveryCost() => cost1 + cost2 * booksCount;
    }
}