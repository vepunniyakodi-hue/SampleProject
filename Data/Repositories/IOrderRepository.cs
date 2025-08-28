using System;
using System.Collections.Generic;
using BusinessEntities;

namespace Data.Repositories
{
    public interface IOrderRepository : IRepository<Order>
    {
        IEnumerable<Order> Get(
            string orderNumber = null,
            int productId = 0,
            string customerName = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string status = null
        );

        void DeleteAll();
    }
}