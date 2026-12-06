using CommerceAPI.Api.DTOs;
using CommerceAPI.Api.Models;

namespace CommerceAPI.Api.Repositories.interfaces;

public interface IProductRepository
{
    Task<Product?> GetProductByIdAsync(int id);

    Task AddAsync(Product product);

    void Update(Product product);

    void Delete(Product product);

    Task<PagedResponse<ProductResponseDto>> GetAllProductsAsync(
        ProductFilterDto filter
    );
}