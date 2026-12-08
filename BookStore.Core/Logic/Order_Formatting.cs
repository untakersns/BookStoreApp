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
            bool isHavingDuplicates = order.WishList.wishList.Count() != order.WishList.wishList.Distinct().Count();
            List<string> books = [];

            foreach (Book book in order.WishList.wishList.Distinct())
            {
                if (isHavingDuplicates)
                {
                    books.Add($"{book.Name} | {order.WishList.wishList.Count(b => b.Id == book.Id)} шт | {book.Price * order.WishList.wishList.Count(b => b.Id == book.Id)} руб");
                }
                else
                {
                    books.Add($"{book.Name} | {book.Price} руб");
                }
            }
            return "Информация о заказе: \n\n" +
                $"{string.Join('\n', books)}\n" +
                $"Итого: {order.WishList.CalculateWishlist().ToString()}\n" +
                $"Скидка {order.DiscountDescription} {order.DiscountAmount}\n" + 
                $"Итого к оплате {order.Result().ToString()}";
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
