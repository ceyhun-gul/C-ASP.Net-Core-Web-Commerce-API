using CommerceAPI.Api.Models;

namespace CommerceAPI.Api.Interfaces;

public interface IProductService
{
    List<Product> GetProducts();

    Product? GetProductById(int id);

    string GetMessage();

    Guid InstanceId { get; }

    Product CreateProduct(Product product);
    
}