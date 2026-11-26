using CommerceAPI.Api.Interfaces;
using CommerceAPI.Api.Models;

namespace CommerceAPI.Api.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product
        {
            Id = 1,

            Name = "MacBook",

            Price = 45000m,

            Stock = 5,

            CategoryId = 1
        },
        new Product
        {
            Id = 2,
            Name = "Test",

            Price = 15000m,

            Stock = 45,

            CategoryId = 2
        }
    };

    public ProductService()
    {
    }

    public List<Product> GetProducts()
    {
        return _products;
    }

    public Product? GetProductById(int id)
    {
        var product = _products.FirstOrDefault(x => x.Id == id);
        return product;
    }

    public string GetMessage()
    {
        return "ProductService başarıyla çalışıyor!!!";
    }
}