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
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly IDocumentSession _documentSession;

        public ProductRepository(IDocumentSession documentSession) : base(documentSession)
        {
            _documentSession = documentSession;
        }

        public IEnumerable<Product> Get(string name = null, string category = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var query = _documentSession.Advanced.DocumentQuery<Product, ProductsListIndex>();

            var hasFirstParameter = false;

            if (!string.IsNullOrEmpty(name))
            {
                query = query.WhereStartsWith("Name", name);
                hasFirstParameter = true;
            }

            if (!string.IsNullOrEmpty(category))
            {
                if (hasFirstParameter)
                {
                    query = query.AndAlso();
                }
                query = query.WhereEquals("Category", category);
                hasFirstParameter = true;
            }

            if (minPrice.HasValue)
            {
                if (hasFirstParameter)
                {
                    query = query.AndAlso();
                }
                query = query.WhereGreaterThanOrEqual("Price", minPrice.Value);
                hasFirstParameter = true;
            }

            if (maxPrice.HasValue)
            {
                if (hasFirstParameter)
                {
                    query = query.AndAlso();
                }
                query = query.WhereLessThanOrEqual("Price", maxPrice.Value);
            }

            return query.ToList();
        }

        public void DeleteAll()
        {
            base.DeleteAll<ProductsListIndex>();
        }
    }
}