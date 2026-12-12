using BookStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Logic
{
    public class Order_Formatting
    {

        public static string SchetFaktura(Order order)
        {
            List<string> books = [];

            foreach (CartItem item in order.Cart.Items)
            {
                books.Add(
                    $"{item.Title} | {item.Quantity} шт | " +
                    $"{item.TotalPrice} руб"
                );
            }

            return "Информация о заказе: \n\n" +
                $"{string.Join('\n', books)}\n" +
                $"{order.Delivery}\n" +
                "=====================================\n" +
                $"Итого: {order.Cart.GetTotalCost()}\n" +
                $"Скидка: {order.DiscountDescription} " +
                $"{order.DiscountAmount}\n" +
                $"Итого к оплате {order.Result()}";
        }

        public static bool SchetFakturaLoadInFile(Order order, string path = @"files\SchetFaktura.txt")
        {
            if (File.Exists(path))
            {
                File.WriteAllText(path, SchetFaktura(order));
                return true;
            }
            return false;
        }
    }
}
