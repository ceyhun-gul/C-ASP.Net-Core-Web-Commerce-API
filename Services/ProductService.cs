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

    public Task<List<Product>> GetAllProductsAsync()
    {
        return _context.Products.ToListAsync();
    }

    public Task<Product?> GetProductByIdAsync(int id)
    {
        return _context.Products.FirstOrDefaultAsync(x => x.Id == id);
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