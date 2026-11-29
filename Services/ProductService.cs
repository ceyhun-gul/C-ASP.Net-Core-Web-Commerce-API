using CommerceAPI.Api.Interfaces;
using CommerceAPI.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CommerceAPI.Api.Services;

public class ProductService : IProductService
{
    private readonly List<Product?>? _products = new()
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
        },
        new Product
        {
            Id = 3,
            Name = "Car",
            Price = 15000m,
            Stock = 5,
            CategoryId = 3
        }
    };

    public Guid InstanceId { get; } = Guid.NewGuid();


    public List<Product> GetProducts()
    {
        return _products!;
    }

    public Product? GetProductById(int id)
    {
        var product = _products!.FirstOrDefault(x => x.Id == id);
        return product;
    }


    public string GetMessage()
    {
        return "ProductService başarıyla çalışıyor!!!";
    }


    public Product CreateProduct(Product product)
    {
        if (_products!.Any(x => x.Id == product.Id))
        {
            Console.WriteLine(1);
            return _products!.First(x => x.Id == product.Id);
        }

        _products!.Add(product);
        return product;
    }
}