using System;
using BusinessEntities;
using Common;
using Core.Factories;
using Data.Repositories;

namespace Core.Services.Orders
{
    [AutoRegister]
    public class DeleteOrderService : IDeleteOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IIdObjectFactory<Order> _orderFactory;
        public DeleteOrderService(IIdObjectFactory<Order> orderFactory, IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
            _orderFactory = orderFactory;
        }

        public void Delete(Guid id)
        {
            _orderFactory.Delete(id);
        }

        public void Delete(Order order)
        {
            _orderRepository.Delete(order);
        }

        public void DeleteAll()
        {
            _orderRepository.DeleteAll();
        }
    }
}