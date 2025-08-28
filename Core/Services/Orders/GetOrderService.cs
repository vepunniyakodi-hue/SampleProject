using System;
using System.Collections.Generic;
using BusinessEntities;
using Common;
using Core.Factories;
using Data.Repositories;

namespace Core.Services.Orders
{
    [AutoRegister]
    public class GetOrderService : IGetOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public GetOrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public Order GetOrder(Guid id)
        {
            return _orderRepository.Get(id);
        }

        public IEnumerable<Order> GetOrders()
        {
            return _orderRepository.Get();
        }

        public IEnumerable<Order> GetOrders(int productId, string orderNumber = null, string customerName = null, DateTime? fromDate = null, DateTime? toDate = null, string status = null)
        {
            throw new NotImplementedException();
        }

        public object GetOrders(Guid? productId, string customerName)
        {
            throw new NotImplementedException();
        }

        // If you have a filtered GetOrders method, you can keep it as well:
        // public IEnumerable<Order> GetOrders(/* filtering params */)
        // {
        //     return _orderRepository.Get(/* filtering params */);
        // }
    }
}