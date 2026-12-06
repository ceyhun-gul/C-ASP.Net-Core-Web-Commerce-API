using CommerceAPI.Api.Data;
using CommerceAPI.Api.Data.UnitOfWork;
using CommerceAPI.Api.DTOs;
using CommerceAPI.Api.Interfaces;
using CommerceAPI.Api.Models;
using CommerceAPI.Api.Repositories.interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CommerceAPI.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    private readonly IUnitOfWork _unitOfWork;

    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        ILogger<ProductService> logger)

    {
        _productRepository = productRepository;

        _unitOfWork = unitOfWork;

        _logger = logger;
    }


    public async Task<Product> CreateProductAsync(Product product)
    {
        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation(
            "Product created successfully. ProductId: {ProductId}",
            product.Id
        );
        return product;
    }

    public async Task<PagedResponse<ProductResponseDto>> GetAllProductsAsync(ProductFilterDto filter)
    {
        return await _productRepository.GetAllProductsAsync(filter);
    }

    public Task<Product?> GetProductByIdAsync(int id)
    {
        return _productRepository.GetProductByIdAsync(id);
    }

    public async Task<Product?> UpdateProductAsync(int id, UpdateProductDto productFromPayload)
    {
        var product = await _productRepository.GetProductByIdAsync(id);
        if (product == null)
        {
            return null;
        }

        product.Name = productFromPayload.Name;
        product.Description = productFromPayload.Description;
        product.Price = productFromPayload.Price;
        product.Stock = productFromPayload.Stock;
        product.CategoryId = productFromPayload.CategoryId;
        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation(
            "Product updated successfully. ProductId: {ProductId}",
            product.Id
        );
        return product;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var foundProduct = await _productRepository.GetProductByIdAsync(id);
        if (foundProduct == null)
        {
            return false;
        }

        _productRepository.Delete(foundProduct);

        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation(
            "Product deleted successfully. ProductId: {ProductId}",
            foundProduct.Id
        );
        return true;
    }
}