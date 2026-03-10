using ApiSecurityProject.DTOs;
using ApiSecurityProject.Models;

namespace ApiSecurityProject.Services.Abstracts;

public interface IProductService
{
    List<Product> GetAll();
    Product? GetById(int id);
    Product Add(ProductDto dto);
}