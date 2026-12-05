using CommerceAPI.Api.Data;
using CommerceAPI.Api.DTOs;
using CommerceAPI.Api.Interfaces;
using CommerceAPI.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CommerceAPI.Api.Services;

public class ProductService : IProductService
{
    private readonly ILogger<ProductService> _logger;
    private readonly AppDbContext _context;

    public ProductService(ILogger<ProductService> logger
        , AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }


    public async Task<Product>? CreateProductAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Product created successfully. ProductId: {ProductId}",
            product.Id
        );
        return product;
    }

    public async Task<PagedResponse<ProductResponseDto>> GetAllProductsAsync(ProductFilterDto filter)
    {
        var query = _context.Products.AsNoTracking();
        if (filter.CategoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == filter.CategoryId);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(x => x.Price <= filter.MaxPrice);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(x => x.Price >= filter.MinPrice);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))

        {
            query = query.Where(x =>
                EF.Functions.ILike(x.Name, $"%{filter.Search}%"));
        }

        var isDescending = filter.SortDirection?.ToLowerInvariant() == "desc";

        query = filter.SortBy?.ToLowerInvariant() switch

        {
            "price" => isDescending
                ? query.OrderByDescending(x => x.Price)
                : query.OrderBy(x => x.Price),

            "stock" => isDescending
                ? query.OrderByDescending(x => x.Stock)
                : query.OrderBy(x => x.Stock),
            "name" => isDescending
                ? query.OrderByDescending(x => x.Name)
                : query.OrderBy(x => x.Name),

            "id" => isDescending
                ? query.OrderByDescending(x => x.Id)
                : query.OrderBy(x => x.Id),
            _ => query.OrderBy(x => x.Id)
        };
        var totalCount = await query.CountAsync();
        query = query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize);

        var items = await query
            .Select(product => new ProductResponseDto

            {
                Id = product.Id,

                Name = product.Name,

                Description = product.Description,

                Price = product.Price,

                Stock = product.Stock,

                CategoryId = product.CategoryId,

                CategoryName = product.Category.Name
            })
            .ToListAsync();
        
        
        var response = new PagedResponse<ProductResponseDto>()
        {
            Items = items,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount,
        };
        return response;
    }

    public Task<Product?> GetProductByIdAsync(int id)
    {
        return _context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Product?> UpdateProductAsync(int id, UpdateProductDto productFromPayload)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(x => x.Id == id);
        if (product == null)
        {
            return null;
        }

        product.Name = productFromPayload.Name;
        product.Description = productFromPayload.Description;
        product.Price = productFromPayload.Price;
        product.Stock = productFromPayload.Stock;
        product.CategoryId = productFromPayload.CategoryId;
        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Product updated successfully. ProductId: {ProductId}",
            product.Id
        );
        return product;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var foundProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (foundProduct == null)
        {
            return false;
        }

        _context.Products.Remove(foundProduct);

        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Product deleted successfully. ProductId: {ProductId}",
            foundProduct.Id
        );
        return true;
    }
}