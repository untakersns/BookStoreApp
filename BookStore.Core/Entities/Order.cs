using System;
using System.Collections.Generic;
using System.Linq;

namespace BookStore.Core.Entities
{
    public class Order(
        Cart cart,
        Delivery delivery,
        IDiscount discountStrategy,
        decimal? salesCardPercent,
        decimal? couponPercent,
        IEnumerable<decimal> amountDiscounts,
        string discountDescription)
    {
        public Cart Cart { get; } = cart;
        public Delivery Delivery { get; } = delivery;

        public IDiscount DiscountStrategy { get; } = discountStrategy;

        private readonly decimal? salesCardPercent = salesCardPercent;
        private readonly decimal? couponPercent = couponPercent;
        private readonly List<decimal> amountDiscounts = amountDiscounts?.ToList() ?? [];
        private readonly string discountDescription =
                string.IsNullOrWhiteSpace(discountDescription)
                    ? "Без скидки"
                    : discountDescription;

        public decimal BooksCost =>
            Cart.GetTotalCost();

        // Применение всех выбранных скидок.
        private decimal CalculateDiscountedPrice()
        {
            return DiscountStrategy.ApplyDiscount(
                BooksCost,
                salesCardPercent,
                couponPercent,
                amountDiscounts);
        }

        public decimal DiscountAmount =>
            BooksCost - CalculateDiscountedPrice();

        public string DiscountDescription =>
            discountDescription;

        public decimal Result()
        {
            return CalculateDiscountedPrice() + Delivery.CalculateDeliveryCost();
        }

        public static decimal CalculateOrder(Order currentOrder)
        {
            if (currentOrder == null)
                return 0m;

            return currentOrder.Result();
        }

        public override string ToString()
        {
            return $"{string.Join('\n', Cart.Items)} \n" +
                   $"{Delivery} \n{Result()} \n";
        }
    }
}
