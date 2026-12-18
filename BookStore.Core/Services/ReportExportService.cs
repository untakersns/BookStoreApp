using BookStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BookStore.Core.Services
{
    public class ReportExportService
    {
        public string GenerateReport(
            List<OrderRecord> orders,
            DateTime startDate,
            DateTime endDate)
        {
            List<OrderRecord> filteredOrders = orders
                .Where(order =>
                    order.OrderDate.Date >= startDate.Date &&
                    order.OrderDate.Date <= endDate.Date)
                .OrderBy(order => order.OrderDate)
                .ToList();

            StringBuilder report = new();

            report.AppendLine("Отчёт о продажах");
            report.AppendLine(
                $"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}");
            report.AppendLine();

            report.AppendLine($"Количество заказов: {filteredOrders.Count}");

            decimal totalRevenue = filteredOrders.Sum(
                order => order.FinalAmount);

            report.AppendLine(
                $"Общая выручка: {totalRevenue.ToString("N2", CultureInfo.GetCultureInfo("ru-RU"))} BYN");

            report.AppendLine();
            report.AppendLine("Список заказов:");

            foreach (OrderRecord order in filteredOrders)
            {
                report.AppendLine(
                    $"Заказ №{order.OrderId} | " +
                    $"Телефон: {order.CustomerPhone} | " +
                    $"Дата: {order.OrderDate:dd.MM.yyyy HH:mm} | " +
                    $"Сумма: {order.FinalAmount:N2} BYN");

                report.AppendLine($"Состав: {order.ItemsSummary}");
                report.AppendLine();
            }

            return report.ToString();
        }

        public void ExportToCsv(
            List<OrderRecord> orders,
            DateTime startDate,
            DateTime endDate,
            string filePath)
        {
            List<OrderRecord> filteredOrders = orders
                .Where(order =>
                    order.OrderDate.Date >= startDate.Date &&
                    order.OrderDate.Date <= endDate.Date)
                .OrderBy(order => order.OrderDate)
                .ToList();

            StringBuilder csv = new();

            csv.AppendLine(
                "Номер заказа;Телефон покупателя;Дата заказа;Состав заказа;Сумма");

            foreach (OrderRecord order in filteredOrders)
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
