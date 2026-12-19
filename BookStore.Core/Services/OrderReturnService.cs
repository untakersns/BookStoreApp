using BookStore.Core.Entities;
using BookStore.Core.Logic;

namespace BookStore.Core.Services
{
    public class OrderReturnService
    {
        private readonly FileLoadCatalog _catalogRepository;
        private readonly FileOrderRepository _orderRepository;

        public OrderReturnService(
            FileLoadCatalog catalogRepository,
            FileOrderRepository orderRepository)
        {
            _catalogRepository = catalogRepository;
            _orderRepository = orderRepository;
        }

        public bool ReturnOrder(string orderId, out string message)
        {
            List<OrderRecord> orders = _orderRepository.GetAllOrders();

            OrderRecord? order = orders.FirstOrDefault(
                item => item.OrderId == orderId);

            if (order == null)
            {
                message = "Заказ не найден.";
                return false;
            }

            if (order.Status == OrderStatus.Returned)
            {
                message = "Этот заказ уже возвращён.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(order.ItemsData))
            {
                message = "В заказе отсутствуют данные о книгах.";
                return false;
            }

            // Разбираем список книг и их количества.
            Dictionary<int, int> returnedBooks = [];

            foreach (string item in order.ItemsData.Split(','))
            {
                string[] parts = item.Split(':');

                if (parts.Length != 2 ||
                    !int.TryParse(parts[0], out int bookId) ||
                    !int.TryParse(parts[1], out int quantity) ||
                    quantity <= 0)
                {
                    message = "Не удалось разобрать состав заказа.";
                    return false;
                }

                if (returnedBooks.ContainsKey(bookId))
                    returnedBooks[bookId] += quantity;
                else
                    returnedBooks.Add(bookId, quantity);
            }

            List<Book> books = _catalogRepository.LoadAll();

            // Проверяем наличие всех книг до изменения остатков.
            foreach (int bookId in returnedBooks.Keys)
            {
                if (!books.Any(book => book.Id == bookId))
                {
                    message = $"Книга с ID {bookId} не найдена в каталоге.";
                    return false;
                }
            }

            // Сохраняем исходные остатки для возможного отката.
            Dictionary<int, int> originalStock = books.ToDictionary(
                book => book.Id,
                book => book.Remaining);

            foreach (Book book in books)
            {
                if (returnedBooks.TryGetValue(
                    book.Id, out int quantity))
                {
                    book.IncreaseStock(quantity);
                }
            }

            order.MarkAsReturned();

            try
            {
                _catalogRepository.SaveBooks(books);
                _orderRepository.UpdateOrder(order);

                message = "Заказ успешно возвращён.";
                return true;
            }
            catch (Exception ex)
            {
                // Пытаемся восстановить исходные остатки.
                foreach (Book book in books)
                    book.Remaining = originalStock[book.Id];

                try
                {
                    _catalogRepository.SaveBooks(books);
                }
                catch
                {
                    message =
                        "Ошибка сохранения возврата. Не удалось восстановить каталог.";
                    return false;
                }

                message = $"Ошибка сохранения возврата: {ex.Message}";
                return false;
            }
        }
    }
}
