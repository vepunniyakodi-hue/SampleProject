using System;
using BusinessEntities;
using Sparrow;

namespace WebApi.Models.Orders
{
    public class OrderData : IdObjectData
    {
        public OrderData(Order order) : base(order)
        {
            OrderNumber = order.OrderNumber;
            CustomerName = order.CustomerName;
            TotalAmount = order.TotalAmount;
            OrderDate = order.OrderDate;
            Status = order.Status;
        }

        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
    }
}