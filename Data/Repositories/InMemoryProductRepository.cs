// Data/Repositories/InMemoryProductRepository.cs
using BusinessEntities;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

public class InMemoryProductRepository : IProductRepository, IRepository<Product>
{
    private static List<Product> _products = new List<Product>();

    // Implementation of IProductRepository.Get
    public IEnumerable<Product> Get(string productName = null, string category = null, decimal? minPrice = null, decimal? maxPrice = null)
    {
        return _products.Where(product =>
            (string.IsNullOrEmpty(productName) || product.Name == productName) &&
            (string.IsNullOrEmpty(category) || product.Category == category) &&
            (!minPrice.HasValue || product.Price >= minPrice.Value) &&
            (!maxPrice.HasValue || product.Price <= maxPrice.Value));
    }

    // Implementation of IProductRepository.DeleteAll
    public void DeleteAll()
    {
        _products.Clear();
    }

    // Implementation of IRepository<Product>.Save
    public void Save(Product entity)
    {
        var existingProduct = _products.FirstOrDefault(product => product.Id == entity.Id);
        if (existingProduct != null)
        {
            _products.Remove(existingProduct);
        }
        _products.Add(entity);
    }

    // Implementation of IRepository<Product>.Delete
    public void Delete(Product entity)
    {
        _products.Remove(entity);
    }

    // Implementation of IRepository<Product>.Get
    public Product Get(Guid id)
    {
        return _products.FirstOrDefault(product => product.Id == id);
    }
    public IEnumerable<Product> GetAll()
    {
        return _products;
    }

}
