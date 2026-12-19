
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Entities
{
    public enum OrderStatus
    {
        Completed,
        Returned
    }

    public class OrderRecord
    {
        public string OrderId { get; private set; }
        public string CustomerPhone { get; private set; }
        public DateTime OrderDate { get; private set; }
        public string ItemsSummary { get; private set; }
        public decimal FinalAmount { get; private set; }
        public string InvoiceText { get; private set; }
        public string ItemsData { get; private set; }
        public OrderStatus Status { get; private set; }

        public OrderRecord(
            string orderId,
            string customerPhone,
            DateTime orderDate,
            string itemsSummary,
            decimal finalAmount,
            string invoiceText,
            string itemsData = "",
            OrderStatus status = OrderStatus.Completed)
        {
            OrderId = orderId;
            CustomerPhone = customerPhone;
            OrderDate = orderDate;
            ItemsSummary = itemsSummary;
            FinalAmount = finalAmount;
            InvoiceText = invoiceText;
            ItemsData = itemsData;
            Status = status;
        }

        public void MarkAsReturned()
        {
            Status = OrderStatus.Returned;
        }
    }
}
