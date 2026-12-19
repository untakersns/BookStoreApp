using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Entities
{
    public class Book(int id,
        string name,
        string author,
        decimal price,
        string genre,
        int remaining,
        string coverFileName,
        string annotation)
    {
        public int Id { get; set; } = id;
        public string Name { get; set; } = name;
        public string Author { get; set; } = author;
        public decimal Price { get; set; } = price;
        public string Genre { get; set; } = genre;
        public int Remaining { get; set; } = remaining;
        public string CoverFileName { get; set; } = coverFileName;
        public string Annotation { get; set; } = annotation;

        public bool DecreaseStock(int quantity)
        {
            if (quantity <= 0 || Remaining < quantity)
                return false;

            Remaining -= quantity;
            return true;
        }

        public void IncreaseStock(int quantity)
        {
            if (quantity <= 0)
                return;

            Remaining += quantity;
        }

        public override string ToString()
        {
            return $"{Id}. Название: {Name} Автор: {Author} Цена: {Price}";
        }
    }
}
