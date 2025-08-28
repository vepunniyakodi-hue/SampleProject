using System;
using System.Collections.Generic;
using System.Net.Http;
using BusinessEntities;
using Common;
using Core.Factories;
using Data.Repositories;

namespace Core.Services.Products
{
    [AutoRegister]
    public class GetProductService : IGetProductService
    {
        private readonly IProductRepository _productRepository;

        public GetProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public HttpResponseMessage GetAllProducts()
        {
            throw new NotImplementedException();
        }

        public Product GetProduct(Guid id)
        {
            return _productRepository.Get(id);
        }

        public IEnumerable<Product> GetProducts()
        {
            return _productRepository.Get();
        }

        public IEnumerable<Product> GetProducts(string name, string category, decimal? minPrice, decimal? maxPrice)
        {
            return _productRepository.Get(name, category, minPrice, maxPrice);
        }
    }
}