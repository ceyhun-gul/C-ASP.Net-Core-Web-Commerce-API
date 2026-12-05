using CommerceAPI.Api.DTOs;
using CommerceAPI.Api.Models;

namespace CommerceAPI.Api.Interfaces;

public interface IProductService
{
    Task<Product?> CreateProductAsync(Product product);

    Task<PagedResponse<ProductResponseDto>> GetAllProductsAsync(ProductFilterDto filter);

    Task<Product?> GetProductByIdAsync(int id);

    Task<Product?> UpdateProductAsync(int id, UpdateProductDto product);

    Task<bool> DeleteProductAsync(int id);
}