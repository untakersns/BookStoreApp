using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Entities
{
    public class CartItem(Book book, int quantity = 1)
    {
        public Book Book { get; private set; } = book;
        public int Quantity { get; set; } = quantity > 0 ? quantity : 1;

        public int BookId => Book.Id;
        public string Title => Book.Name;
        public decimal Price => Book.Price;
        public decimal TotalPrice => Price * Quantity;

        public void IncreaseQuantity(int amount)
        {
            if (amount > 0)
                Quantity += amount;
        }

        public void SetQuantity(int newQuantity)
        {
            if (newQuantity > 0)
               Quantity = newQuantity; 
        }

        public override string ToString()
        {
            return $"{Book.Name} (x{Quantity})";
        }
    }
}
