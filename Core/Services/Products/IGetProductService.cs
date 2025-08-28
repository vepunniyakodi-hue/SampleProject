using System;
using System.Collections.Generic;
using System.Net.Http;
using BusinessEntities;

namespace Core.Services.Products
{
    public interface IGetProductService
    {
        Product GetProduct(Guid id);
        HttpResponseMessage GetAllProducts();

        IEnumerable<Product> GetProducts(string name = null, string category = null, decimal? minPrice = null, decimal? maxPrice = null);
    }
}