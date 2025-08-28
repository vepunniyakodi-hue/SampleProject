using System;
using System.Collections.Generic;
using BusinessEntities;

namespace Core.Services.Orders
{
    public interface IUpdateOrderService
    {
        void Update(Order order, string orderNumber, string customerName, DateTime orderDate, decimal totalAmount, string status, IEnumerable<string> items);
    }
}