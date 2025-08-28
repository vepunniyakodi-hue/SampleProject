using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using BusinessEntities;
using Core.Services.Orders;
using WebApi.Models.Orders;

namespace WebApi.Controllers
{
    [RoutePrefix("orders")]
    public class OrderController : BaseApiController
    {
        private readonly ICreateOrderService _createOrderService;
        private readonly IDeleteOrderService _deleteOrderService;
        private readonly IGetOrderService _getOrderService;
        private readonly IUpdateOrderService _updateOrderService;

        public OrderController(
            ICreateOrderService createOrderService,
            IDeleteOrderService deleteOrderService,
            IGetOrderService getOrderService,
            IUpdateOrderService updateOrderService)
        {
            _createOrderService = createOrderService;
            _deleteOrderService = deleteOrderService;
            _getOrderService = getOrderService;
            _updateOrderService = updateOrderService;
        }

        [Route("")]
        [HttpPost]
        public HttpResponseMessage CreateOrder([FromBody] OrderModel model)
        {
            var orderId = Guid.NewGuid();
            var order = _createOrderService.Create(orderId, model.OrderNumber, model.CustomerName, model.OrderDate, model.TotalAmount, model.Status, model.Items);
            return Found(new OrderData(order)); // OrderData should include the GUID
        }


        [Route("{orderId:guid}")]
        [HttpPut]
        public HttpResponseMessage UpdateOrder(Guid orderId, [FromBody] OrderModel model)
        {
            var order = _getOrderService.GetOrder(orderId);
            if (order == null)
                return DoesNotExist();

            _updateOrderService.Update(order, model.OrderNumber, model.CustomerName, model.OrderDate, model.TotalAmount, model.Status, model.Items);
            return Found(new OrderData(order));
        }

        [Route("{orderId:guid}")]
        [HttpDelete]
        public HttpResponseMessage DeleteOrder(Guid orderId)
        {
            var order = _getOrderService.GetOrder(orderId);
            if (order == null)
                return DoesNotExist();

            _deleteOrderService.Delete(order);
            return Found();
        }

        [Route("{orderId:guid}")]
        [HttpGet]
        public HttpResponseMessage GetOrder(Guid orderId)
        {
            var order = _getOrderService.GetOrder(orderId);
            return Found(new OrderData(order));
        }

        [Route("list")]
        [HttpGet]
        public HttpResponseMessage GetAllOrders()
        {
            var orders = _getOrderService.GetOrders()
                                         .Select(o => new OrderData(o))
                                         .ToList();
            return Found(orders);
        }

        [Route("clear")]
        [HttpDelete]
        public HttpResponseMessage DeleteAllOrders()
        {
            _deleteOrderService.DeleteAll();
            return Found();
        }
    }
}