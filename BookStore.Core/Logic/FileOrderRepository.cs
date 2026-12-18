using BookStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BookStore.Core.Logic
{
    public class FileOrderRepository(string filePath)
    {
        private string FilePath { get; set; } = filePath;

        public void SaveOrder(OrderRecord record)
        {
            string? directory = Path.GetDirectoryName(FilePath);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string invoiceText = record.InvoiceText
                .Replace("\r\n", "\n")
                .Replace("\n", "|");

            string line = string.Join(";",
                record.OrderId,
                record.CustomerPhone,
                record.OrderDate.ToString(
                    "O", CultureInfo.InvariantCulture),
                record.ItemsSummary,
                record.FinalAmount.ToString(
                    CultureInfo.InvariantCulture),
                record.ItemsData,
                invoiceText);

            File.AppendAllText(
                FilePath,
                line + Environment.NewLine);
        }

        public List<OrderRecord> GetOrdersByPhone(string phone)
        {
            List<OrderRecord> orders = [];

            if (!File.Exists(FilePath))
                return orders;

            string[] lines = File.ReadAllLines(FilePath);

            foreach (string line in lines)
            {
                string[] fields = line.Split(';', 7);

                if (fields.Length < 6)
                    continue;

                if (!string.Equals(
                    fields[1].Trim(),
                    phone,
                    StringComparison.Ordinal))
                    continue;

                if (!DateTime.TryParse(
                    fields[2],
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out DateTime orderDate))
                    continue;

                if (!decimal.TryParse(
                    fields[4],
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal finalAmount))
                    continue;

                string itemsData = "";
                string invoiceField;

                if (fields.Length == 7)
                {
                    itemsData = fields[5];
                    invoiceField = fields[6];
                }
                else
                {
                    invoiceField = fields[5];
                }

                string invoiceText = invoiceField
                    .Replace("|", Environment.NewLine);

                OrderRecord record = new(
                    fields[0],
                    fields[1],
                    orderDate,
                    fields[3],
                    finalAmount,
                    invoiceText,
                    itemsData);

                orders.Add(record);
            }

            return orders
                .OrderByDescending(order => order.OrderDate)
                .ToList();
        }

        public decimal GetTotalSpentByPhone(string phone)
        {
            return GetOrdersByPhone(phone)
                .Sum(order => order.FinalAmount);
        }

        public List<OrderRecord> GetAllOrders()
        {
            List<OrderRecord> orders = [];

            if (!File.Exists(FilePath))
                return orders;

            string[] lines = File.ReadAllLines(FilePath);

            foreach (string line in lines)
            {
                string[] fields = line.Split(';', 7);

                if (fields.Length < 6)
                    continue;

                if (!DateTime.TryParse(
                    fields[2],
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out DateTime orderDate))
                    continue;

                if (!decimal.TryParse(
                    fields[4],
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal finalAmount))
                    continue;

                string itemsData = "";
                string invoiceField;

                if (fields.Length == 7)
                {
                    itemsData = fields[5];
                    invoiceField = fields[6];
                }
                else
                {
                    invoiceField = fields[5];
                }

                string invoiceText = invoiceField
                    .Replace("|", Environment.NewLine);

                OrderRecord record = new(
                    fields[0],
                    fields[1],
                    orderDate,
                    fields[3],
                    finalAmount,
                    invoiceText,
                    itemsData);

                orders.Add(record);
            }

            return orders
                .OrderByDescending(order => order.OrderDate)
                .ToList();
        }
        
    }
}
