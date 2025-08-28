using System;
using System.Collections.Generic;
using System.Linq;
using BusinessEntities;
using Common;
using Data.Indexes;
using Raven.Client;
using Raven.Client.Documents.Session;

namespace Data.Repositories
{
    [AutoRegister]
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        private readonly IDocumentSession _documentSession;

        public OrderRepository(IDocumentSession documentSession) : base(documentSession)
        {
            _documentSession = documentSession;
        }

        public IEnumerable<Order> Get(
            string orderNumber = null,
            int productId = 0,
            string customerName = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string status = null)
        {
            var query = _documentSession.Advanced.DocumentQuery<Order, OrdersListIndex>();
            var hasFirstParameter = false;

            if (!string.IsNullOrEmpty(orderNumber))
            {
                query = query.WhereStartsWith("OrderNumber", orderNumber);
                hasFirstParameter = true;
            }

            if (!string.IsNullOrEmpty(customerName))
            {
                if (hasFirstParameter) query = query.AndAlso();
                query = query.WhereStartsWith("CustomerName", customerName);
                hasFirstParameter = true;
            }

            if (fromDate.HasValue)
            {
                if (hasFirstParameter) query = query.AndAlso();
                query = query.WhereGreaterThanOrEqual("OrderDate", fromDate.Value);
                hasFirstParameter = true;
            }

            if (toDate.HasValue)
            {
                if (hasFirstParameter) query = query.AndAlso();
                query = query.WhereLessThanOrEqual("OrderDate", toDate.Value);
                hasFirstParameter = true;
            }

            if (!string.IsNullOrEmpty(status))
            {
                if (hasFirstParameter) query = query.AndAlso();
                query = query.WhereEquals("Status", status);
            }

            return query.ToList();
        }

        public void DeleteAll()
        {
            base.DeleteAll<OrdersListIndex>();
        }
    }
}