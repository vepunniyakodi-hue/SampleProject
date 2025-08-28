

using BusinessEntities;
using Common;
using System.Collections.Generic;
using System;

namespace Core.Services.Orders
{
    [AutoRegister(AutoRegisterTypes.Singleton)]
    public class UpdateOrderService : IUpdateOrderService
    {
        public void Update(Order order, string orderNumber, string customerName, DateTime orderDate, decimal totalAmount, string status, IEnumerable<string> itesm)
        {
            order.SetOrderNumber(orderNumber);
            order.SetCustomerName(customerName);
            order.SetOrderDate(orderDate);
            order.SetTotalAmount(totalAmount);
            order.SetStatus(status);
            order.SetItems(itesm);
        }
    }
}