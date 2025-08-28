// Data/Repositories/InMemoryOrderRepository.cs
using BusinessEntities;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

public class InMemoryOrderRepository : IOrderRepository, IRepository<Order> // Implement both interfaces
{
    private static List<Order> _orders = new List<Order>();

    // Implementation of IOrderRepository.Get
    public IEnumerable<Order> Get(string orderNumber = null, int productId = 0, string customerName = null, DateTime? fromDate = null, DateTime? toDate = null, string status = null)
    {
        return _orders.Where(order =>
            (string.IsNullOrEmpty(orderNumber) || order.OrderNumber == orderNumber) &&
            (productId == 0 || order.Items.Any(item => item.Contains(productId.ToString()))) &&
            (string.IsNullOrEmpty(customerName) || order.CustomerName == customerName) &&
            (!fromDate.HasValue || order.OrderDate >= fromDate.Value) &&
            (!toDate.HasValue || order.OrderDate <= toDate.Value) &&
            (string.IsNullOrEmpty(status) || order.Status == status));
    }

    // Implementation of IOrderRepository.DeleteAll
    public void DeleteAll()
    {
        _orders.Clear();
    }

    // Implementation of IRepository<Order>.Save
    public void Save(Order entity)
    {
        var existingOrder = _orders.FirstOrDefault(order => order.OrderNumber == entity.OrderNumber);
        if (existingOrder != null)
        {
            _orders.Remove(existingOrder);
        }
        _orders.Add(entity);
    }

    // Implementation of IRepository<Order>.Delete
    public void Delete(Order entity)
    {
        _orders.Remove(entity);
    }

    // Implementation of IRepository<Order>.Get
    public Order Get(Guid id)
    {
        return _orders.FirstOrDefault(order => order.Id == id);
    }
    public IEnumerable<Order> GetAll()
    {
        return _orders;
    }

}
