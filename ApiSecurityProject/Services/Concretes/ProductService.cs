using ApiSecurityProject.DTOs;
using ApiSecurityProject.Models;
using ApiSecurityProject.Services.Abstracts;

namespace ApiSecurityProject.Services.Concretes;

public class ProductService : IProductService
{
    private static List<Product> products = new List<Product>()
    {
        new Product { Id = 1, Name = "Phone", Price = 1200 },
        new Product { Id = 2, Name = "Laptop", Price = 2500 },
        new Product { Id = 3, Name = "Tablet", Price = 900 },
        new Product { Id = 4, Name = "Smart Watch", Price = 500 },
        new Product { Id = 5, Name = "Headphones", Price = 300 }
    };

    public List<Product> GetAll()
    {
        return products;
    }

    public Product? GetById(int id)
    {
        return products.FirstOrDefault(x => x.Id == id);
    }

    public Product Add(ProductDto dto)
    {
        var product = new Product
        {
            Id = products.Count + 1,
            Name = dto.Name,
            Price = dto.Price
        };

        products.Add(product);
        return product;
    }
}