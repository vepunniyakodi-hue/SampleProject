using System.Linq;
using BusinessEntities;
//using Raven.Abstractions.Indexing;
using Raven.Client.Documents.Indexes;
//using Raven.Client.Indexes;

namespace Data.Indexes
{
    public class OrdersListIndex : AbstractIndexCreationTask<Order>
    {
        public OrdersListIndex()
        {
            Map = orders => from order in orders
                            select new
                            {
                                order.OrderNumber,
                                order.CustomerName,
                                order.Status,
                                order.OrderDate
                            };

            // Exact indexing for fields commonly filtered
            Index(x => x.Status, FieldIndexing.Exact);
            Index(x => x.CustomerName, FieldIndexing.Search); // Optional: for text search
        }
    }
}