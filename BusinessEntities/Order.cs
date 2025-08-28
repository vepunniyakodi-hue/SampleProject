using System;
using System.Collections.Generic;
using Common.Extensions;

namespace BusinessEntities
{
    public class Order : IdObject
    {
        private readonly List<string> _items = new List<string>();
        private string _orderNumber;
        private string _customerName;
        private DateTime _orderDate;
        private decimal _totalAmount;
        private string _status;

        public string OrderNumber
        {
            get => _orderNumber;
            private set => _orderNumber = value;
        }

        public string CustomerName
        {
            get => _customerName;
            private set => _customerName = value;
        }

        public DateTime OrderDate
        {
            get => _orderDate;
            private set => _orderDate = value;
        }

        public decimal TotalAmount
        {
            get => _totalAmount;
            private set => _totalAmount = value;
        }

        public string Status
        {
            get => _status;
            private set => _status = value;
        }

        public IEnumerable<string> Items
        {
            get => _items;
            private set => _items.Initialize(value);
        }

        public void SetOrderNumber(string orderNumber)
        {
            if (string.IsNullOrEmpty(orderNumber))
                throw new ArgumentNullException("Order number was not provided.");
            _orderNumber = orderNumber;
        }

        public void SetCustomerName(string customerName)
        {
            if (string.IsNullOrEmpty(customerName))
                throw new ArgumentNullException("Customer name was not provided.");
            _customerName = customerName;
        }

        public void SetOrderDate(DateTime orderDate)
        {
            _orderDate = orderDate;
        }

        public void SetTotalAmount(decimal totalAmount)
        {
            if (totalAmount < 0)
                throw new ArgumentException("Total amount cannot be negative.");
            _totalAmount = totalAmount;
        }

        public void SetStatus(string status)
        {
            _status = status ?? string.Empty;
        }

        public void SetItems(IEnumerable<string> items)
        {
            _items.Initialize(items);
        }
    }
}