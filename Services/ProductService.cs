using CommerceAPI.Api.DTOs;
using CommerceAPI.Api.Interfaces;
using CommerceAPI.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CommerceAPI.Api.Services;

public class ProductService : IProductService
{
    private readonly ILogger<ProductService> _logger;

    public ProductService(ILogger<ProductService> logger)
    {
        _logger = logger;
    }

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
        var newProduct = new Product
        {
            Id = _products.Any() ? _products.Max(x => x.Id) + 1 : 1,

            Name = product.Name,

            Description = product.Description,

            Price = product.Price,

            Stock = product.Stock,

            CategoryId = product.CategoryId
        };
        _products!.Add(newProduct);
        _logger.LogInformation(
            "Product created successfully. ProductId: {ProductId}",
            newProduct.Id
        );
        return newProduct;
    }
}