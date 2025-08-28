using System;
using System.Collections.Generic;
using BusinessEntities;

namespace Core.Services.Orders
{
    public interface ICreateOrderService
    {
        Order Create(Guid id, string orderNumber,  string customerName, DateTime orderDate, decimal totalAmount, string status, IEnumerable<string> items);
    }
}