using BookStore.Core.Entities;
using BookStore.Core.Logic;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BookStore.Core.Services
{
    public class ReportExportService(FileOrderRepository orderRepository)
    {
        private FileOrderRepository OrderRepository { get; set; } = orderRepository;

        public List<OrderRecord> GenerateReport(DateTime from, DateTime to)
        {
            return OrderRepository.GetAllOrders()
                .Where(order =>
                    order.OrderDate.Date >= from.Date &&
                    order.OrderDate.Date <= to.Date)
                .OrderBy(order => order.OrderDate)
                .ToList();
        }

        public void ExportToCsv(
            string filePath,
            IEnumerable<OrderRecord> orders)
        {
            StringBuilder csv = new();

            csv.AppendLine(
                "Номер заказа;Телефон покупателя;Дата заказа;Состав заказа;Сумма");

            foreach (OrderRecord order in orders)
            {
                string itemsSummary = order.ItemsSummary
                    .Replace("\"", "\"\"");

                csv.AppendLine(
                    $"{order.OrderId};" +
                    $"{order.CustomerPhone};" +
                    $"{order.OrderDate:dd.MM.yyyy HH:mm};" +
                    $"\"{itemsSummary}\";" +
                    $"{order.FinalAmount.ToString(CultureInfo.InvariantCulture)}");
            }

            File.WriteAllText(
                filePath,
                csv.ToString(),
                new UTF8Encoding(true));
        }
    }
}
