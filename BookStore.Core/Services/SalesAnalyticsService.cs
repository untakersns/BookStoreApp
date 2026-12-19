using BookStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Services
{
    
    public class SalesAnalyticsService
    {
        private readonly List<Book> _catalog;
        private readonly List<OrderRecord> _orders;

        public SalesAnalyticsService(
            List<Book> catalog,
            List<OrderRecord> orders)
        {
            _catalog = catalog;
            _orders = orders;
        }

        public Dictionary<string, int> GetSalesByGenre()
        {
            Dictionary<string, int> salesByGenre = [];

            foreach (OrderRecord order in _orders)
            {
                if (order.Status == OrderStatus.Returned)
                    continue;

                if (string.IsNullOrWhiteSpace(order.ItemsData))
                    continue;

                string[] items = order.ItemsData.Split(',');

                foreach (string item in items)
                {
                    string[] parts = item.Split(':');

                    if (parts.Length != 2)
                        continue;

                    if (!int.TryParse(parts[0], out int bookId))
                        continue;

                    if (!int.TryParse(parts[1], out int quantity))
                        continue;

                    Book? book = _catalog.FirstOrDefault(
                        book => book.Id == bookId);

                    if (book == null)
                        continue;

                    if (salesByGenre.ContainsKey(book.Genre))
                        salesByGenre[book.Genre] += quantity;
                    else
                        salesByGenre.Add(book.Genre, quantity);
                }
            }

            return salesByGenre;
        }

        public Book? GetMostPopularBook()
        {
            Dictionary<int, int> bookSales = [];

            foreach (Book book in _catalog)
                bookSales[book.Id] = 0;

            foreach (OrderRecord order in _orders)
            {
                if (order.Status == OrderStatus.Returned)
                    continue;

                if (string.IsNullOrWhiteSpace(order.ItemsData))
                    continue;

                string[] items = order.ItemsData.Split(',');

                foreach (string item in items)
                {
                    string[] parts = item.Split(':');

                    if (parts.Length != 2)
                        continue;

                    if (!int.TryParse(parts[0], out int bookId))
                        continue;

                    if (!int.TryParse(parts[1], out int quantity))
                        continue;

                    if (bookSales.ContainsKey(bookId))
                        bookSales[bookId] += quantity;
                }
            }

            if (bookSales.Count == 0)
                return null;

            int mostPopularId = bookSales
                .OrderByDescending(pair => pair.Value)
                .First().Key;

            return _catalog.FirstOrDefault(
                book => book.Id == mostPopularId);
        }

        public Book? GetLeastPopularBook()
        {
            Dictionary<int, int> bookSales = [];

            foreach (Book book in _catalog)
                bookSales[book.Id] = 0;

            foreach (OrderRecord order in _orders)
            {
                if (order.Status == OrderStatus.Returned)
                    continue;

                if (string.IsNullOrWhiteSpace(order.ItemsData))
                    continue;

                string[] items = order.ItemsData.Split(',');

                foreach (string item in items)
                {
                    string[] parts = item.Split(':');

                    if (parts.Length != 2)
                        continue;

                    if (!int.TryParse(parts[0], out int bookId))
                        continue;

                    if (!int.TryParse(parts[1], out int quantity))
                        continue;

                    if (bookSales.ContainsKey(bookId))
                        bookSales[bookId] += quantity;
                }
            }

            if (bookSales.Count == 0)
                return null;

            int leastPopularId = bookSales
                .OrderBy(pair => pair.Value)
                .First().Key;

            return _catalog.FirstOrDefault(
                book => book.Id == leastPopularId);
        }

        public decimal GetTotalRevenue()
        {
            return _orders
                .Where(order => order.Status == OrderStatus.Completed)
                .Sum(order => order.FinalAmount);
        }

        public decimal GetMaxOrderAmount()
        {
            List<OrderRecord> completedOrders = _orders
                .Where(order => order.Status == OrderStatus.Completed)
                .ToList();

            if (completedOrders.Count == 0)
                return 0m;

            return completedOrders.Max(order => order.FinalAmount);
        }

        public int GetTotalOrdersCount()
        {
            return _orders.Count(
                order => order.Status == OrderStatus.Completed);
        }

        public List<Book> GetTopSellingBooks()
        {
            Dictionary<int, int> bookSales = [];

            foreach (Book book in _catalog)
                bookSales[book.Id] = 0;

            foreach (OrderRecord order in _orders)
            {
                if (order.Status == OrderStatus.Returned)
                    continue;

                if (string.IsNullOrWhiteSpace(order.ItemsData))
                    continue;

                string[] items = order.ItemsData.Split(',');

                foreach (string item in items)
                {
                    string[] parts = item.Split(':');

                    if (parts.Length != 2)
                        continue;

                    if (!int.TryParse(parts[0], out int bookId))
                        continue;

                    if (!int.TryParse(parts[1], out int quantity))
                        continue;

                    if (bookSales.ContainsKey(bookId))
                        bookSales[bookId] += quantity;
                }
            }

            return _catalog
                .OrderByDescending(book => bookSales[book.Id])
                .Take(5)
                .ToList();
        }

        public Dictionary<Book, int> GetTopSellingBooksWithCount()
        {
            Dictionary<int, int> bookSales = [];

            foreach (Book book in _catalog)
                bookSales[book.Id] = 0;

            foreach (OrderRecord order in _orders)
            {
                if (order.Status == OrderStatus.Returned)
                    continue;

                if (string.IsNullOrWhiteSpace(order.ItemsData))
                    continue;

                string[] items = order.ItemsData.Split(',');

                foreach (string item in items)
                {
                    string[] parts = item.Split(':');

                    if (parts.Length != 2)
                        continue;

                    if (!int.TryParse(parts[0], out int bookId))
                        continue;

                    if (!int.TryParse(parts[1], out int quantity))
                        continue;

                    if (bookSales.ContainsKey(bookId))
                        bookSales[bookId] += quantity;
                }
            }

            Dictionary<Book, int> result = [];

            foreach (Book book in _catalog
                .OrderByDescending(book => bookSales[book.Id])
                .Take(5))
            {
                result.Add(book, bookSales[book.Id]);
            }

            return result;
        }
    }
    
}
