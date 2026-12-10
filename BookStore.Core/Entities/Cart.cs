using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Entities
{
    public class Cart
    {
        private readonly List<CartItem> _items;
        public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

        public Cart()
        {
            _items = [];
        }

        //добавить книгу в корзину
        public bool AddBook(Book book, int quantity = 1)
        {
            // Проверяем входные данные.
            if (book == null || quantity <= 0 || book.Remaining <= 0)
                return false;

            CartItem? existingItem = _items.FirstOrDefault(
                item => item.BookId == book.Id
            );

            int currentQuantity = existingItem?.Quantity ?? 0;

            if (currentQuantity + quantity > book.Remaining)
                return false;

            if (existingItem != null)
            {
                existingItem.IncreaseQuantity(quantity);
            }
            else
            {
                _items.Add(new CartItem(book, quantity));
            }

            return true;
        }

        public int GetBookQuantity(int bookId)
        {
            CartItem? item = _items.FirstOrDefault(
                item => item.BookId == bookId
            );

            return item?.Quantity ?? 0;
        }

        public bool UpdateQuantity(int bookId, int newQuantity)
        {
            CartItem? item = _items.FirstOrDefault(
                item => item.BookId == bookId
            );

            if (item == null)
                return false;

            if (newQuantity <= 0)
            {
                _items.Remove(item);
                return true;
            }

            // Проверяем складской остаток.
            if (newQuantity > item.Book.Remaining)
                return false;

            item.SetQuantity(newQuantity);
            return true;
        }

        public void RemoveBook(int bookId)
        {
            CartItem? item = _items.FirstOrDefault(
                item => item.BookId == bookId
            );

            if (item != null)
                _items.Remove(item);
        }
        public void RemoveOne(int bookId)
        {
            var item = _items.FirstOrDefault(x => x.BookId == bookId);

            if (item == null)
                return;

            if (item.Quantity > 1)
                item.Quantity--;
            else
                _items.Remove(item);
        }
        public void Clear()
        {
            _items.Clear();
        }

        public decimal GetTotalCost()
        {
            return _items.Sum(item => item.TotalPrice);
        }
    }
}
