using CommerceAPI.Api.DTOs;
using CommerceAPI.Api.Models;

namespace CommerceAPI.Api.Interfaces;

public interface IProductService
{
    List<Product> GetProducts();

    Product? GetProductById(int id);


    Product CreateProduct(Product product);
}