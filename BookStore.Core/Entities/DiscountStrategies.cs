using System;
using System.Collections.Generic;
using System.Linq;

namespace BookStore.Core.Entities
{
    public class CompositeDiscount : IDiscount
    {
        private readonly List<IDiscount> strategies;

        public string Description => strategies.Count == 0
            ? "Без скидки"
            : string.Join(" + ", strategies.Select(s => s.Description));

        public CompositeDiscount(IEnumerable<IDiscount> strategies)
        {
            this.strategies = strategies?.ToList() ?? [];
        }

        public decimal ApplyDiscount(
            decimal total,
            decimal? salesCardPercent,
            decimal? couponPercent,
            List<decimal> amountDiscounts)
        {
            foreach (IDiscount strategy in strategies)
            {
                total = strategy.ApplyDiscount(
                    total, salesCardPercent, couponPercent, amountDiscounts);
            }

            return total;
        }
    }

    public class DiscountBuilder
    {
        private SalesCard? salesCard;
        private PercentCoupon? percentCoupon;
        private readonly List<AmountCoupon> amountCoupons = [];
        private CumulativeDiscount? cumulativeDiscount;

        public SalesCard? SetSalesCard(SalesCard card)
        {
            if (card == null)
                return null;

            SalesCard? previous = salesCard;
            salesCard = card;
            return previous;
        }

        public bool AddCoupon(Coupon coupon, out Coupon? replacedCoupon)
        {
            replacedCoupon = null;

            switch (coupon)
            {
                case PercentCoupon percent:
                    if (percentCoupon != null)
                        return false;

                    percentCoupon = percent;
                    return true;

                case AmountCoupon amount:
                    if (amountCoupons.Any(existing =>
                        string.Equals(existing.Name, amount.Name,
                            StringComparison.OrdinalIgnoreCase)))
                        return false;

                    amountCoupons.Add(amount);
                    return true;

                default:
                    return false;
            }
        }

        public IDiscount Build()
        {
            List<IDiscount> strategies = [];

            if (salesCard != null)
                strategies.Add(new SalesCardDiscount());

            if (percentCoupon != null)
                strategies.Add(new CouponPercentDiscount());

            if (amountCoupons.Count > 0)
                strategies.Add(new CouponAmountDiscount());

            if (cumulativeDiscount != null)
                strategies.Add(cumulativeDiscount);

            return new CompositeDiscount(strategies);
        }

        public (decimal? SalesCardPercent, decimal? CouponPercent, List<decimal> AmountDiscounts)
            GetDiscountValues()
        {
            return (
                salesCard?.SalesAmount,
                percentCoupon?.DiscountPercent,
                amountCoupons.Select(c => c.DiscountAmount).ToList()
            );
        }

        public List<string> GetUsedCouponNames()
        {
            List<string> names = [];

            if (percentCoupon != null)
                names.Add(percentCoupon.Name);

            names.AddRange(amountCoupons.Select(c => c.Name));

            return names;
        }

        public string GetDiscountDescription()
        {
            List<string> descriptions = [];

            if (salesCard != null)
                descriptions.Add(
                    $"Скидочная карта #{salesCard.Number} (-{salesCard.SalesAmount}%)");

            if (percentCoupon != null)
                descriptions.Add(
                    $"Купон #{percentCoupon.Name} (-{percentCoupon.DiscountPercent}%)");

            descriptions.AddRange(amountCoupons.Select(c =>
                $"Купон #{c.Name} (-{c.DiscountAmount} руб.)"));

            if (cumulativeDiscount != null)
                descriptions.Add(cumulativeDiscount.Description);

            return descriptions.Count == 0
                ? "Без скидки"
                : string.Join(" + ", descriptions);
        }

        public void Clear()
        {
            salesCard = null;
            percentCoupon = null;
            amountCoupons.Clear();
        }

        public void ClearSalesCard()
        {
            salesCard = null;
        }

        public bool RemoveCoupon(string couponName)
        {
            if (percentCoupon?.Name == couponName)
            {
                percentCoupon = null;
                return true;
            }

            AmountCoupon? coupon = amountCoupons
                .FirstOrDefault(c => c.Name == couponName);

            if (coupon == null)
                return false;

            amountCoupons.Remove(coupon);
            return true;
        }

        public void SetCumulativeDiscount(decimal totalSpent)
        {
            cumulativeDiscount = new CumulativeDiscount(totalSpent);
        }
    }

    public interface IDiscount
    {
        decimal ApplyDiscount(
            decimal total,
            decimal? salesCardPercent,
            decimal? couponPercent,
            List<decimal> amountDiscounts);

        string Description { get; }
    }

    public class SalesCardDiscount : IDiscount
    {
        public string Description => "Скидка по карте";

        public decimal ApplyDiscount(
            decimal total, decimal? salesCardPercent,
            decimal? couponPercent, List<decimal> amountDiscounts)
        {
            if (salesCardPercent == null)
                return total;

            decimal discount = total * salesCardPercent.Value / 100m;
            return Math.Max(0m, total - discount);
        }
    }

    public class CouponPercentDiscount : IDiscount
    {
        public string Description => "Процентный купон";

        public decimal ApplyDiscount(
            decimal total, decimal? salesCardPercent,
            decimal? couponPercent, List<decimal> amountDiscounts)
        {
            if (couponPercent is null)
                return total;

            decimal discount = total * couponPercent.Value / 100m;
            return Math.Max(0m, total - discount);
        }
    }

    public class CouponAmountDiscount : IDiscount
    {
        public string Description => "Купоны на фиксированную сумму";

        public decimal ApplyDiscount(
            decimal total, decimal? salesCardPercent,
            decimal? couponPercent, List<decimal> amountDiscounts)
        {
            foreach (decimal amount in amountDiscounts)
                total = Math.Max(0m, total - amount);

            return total;
        }
    }

    public class CumulativeDiscount : IDiscount
    {
        private readonly decimal TotalSpent;

        public string Description => "Накопительная скидка";

        public CumulativeDiscount(decimal totalSpent)
        {
            TotalSpent = totalSpent;
        }

        public decimal ApplyDiscount(
            decimal total,
            decimal? salesCardPercent,
            decimal? couponPercent,
            List<decimal> amountDiscounts)
        {
            decimal discountPercent = TotalSpent switch
            {
                >= 1000m => 5m,
                >= 500m => 3m,
                >= 200m => 2m,
                _ => 0m
            };

            decimal discount = total * discountPercent / 100m;

            return Math.Max(0m, total - discount);
        }
    }
}
