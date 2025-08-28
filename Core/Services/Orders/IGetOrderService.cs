using System;
using System.Collections.Generic;
using BusinessEntities;

namespace Core.Services.Orders
{
    public interface IGetOrderService
    {
        Order GetOrder(Guid id);

        IEnumerable<Order> GetOrders(int productId, string orderNumber = null, string customerName = null, DateTime? fromDate = null, DateTime? toDate = null, string status = null);
        object GetOrders(Guid? productId, string customerName);
        IEnumerable<Order> GetOrders();
    }
}