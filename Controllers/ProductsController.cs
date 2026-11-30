using CommerceAPI.Api.DTOs;
using CommerceAPI.Api.Interfaces;
using CommerceAPI.Api.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CommerceAPI.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IValidator<CreateProductDto> _validator;

    public ProductsController(IProductService productService, IValidator<CreateProductDto> validator)
    {
        _productService = productService;
        _validator = validator;
    }


    [HttpGet]
    public IActionResult GetProducts()
    {
        // throw new Exception("test");
        var products = _productService.GetProducts()
            .Select(product => new ProductResponseDto

            {
                Id = product.Id,

                Name = product.Name,

                Description = product.Description,

                Price = product.Price,

                Stock = product.Stock,

                CategoryId = product.CategoryId
            })
            .ToList();
        var response = new ApiResponse<List<ProductResponseDto>>

        {
            Success = true,

            Message = "Ürünler başarıyla listelendi.",

            Data = products,

            Errors = null
        };
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto product)
    {
        var validationResult = await _validator.ValidateAsync(product);
        if (!validationResult.IsValid)

        {
            var errorMessages = validationResult.Errors
                .Select(x => x.ErrorMessage)
                .ToList();
            var responseWithErrors = new ApiResponse<List<ProductResponseDto>>
            {
                Success = false,
                Data = null,
                Errors = errorMessages,
                Message = validationResult.Errors.FirstOrDefault().ErrorMessage
            };
            return BadRequest(responseWithErrors);
        }

        var createdProductFromApi = new Product

        {
            Name = product.Name,

            Description = product.Description,

            Price = product.Price,

            Stock = product.Stock,

            CategoryId = product.CategoryId
        };

        var createdProduct = _productService.CreateProduct(createdProductFromApi);

        if (createdProduct == null)
        {
            var newResponse = new ApiResponse<ProductResponseDto>
            {
                Success = false,
                Data = null,
                Errors = null,
                Message = "Bu ID ile bir ürün zaten mevcut."
            };
            return Conflict(newResponse);
        }

        var productFromDto = new ProductResponseDto

        {
            Id = createdProduct.Id,

            Name = createdProduct.Name,

            Description = createdProduct.Description,

            Price = createdProduct.Price,

            Stock = createdProduct.Stock,

            CategoryId = createdProduct.CategoryId
        };

        var response = new ApiResponse<ProductResponseDto>

        {
            Success = true,

            Message = "Ürünler başarıyla oluşturuldu.",

            Data = productFromDto,

            Errors = null
        };
        return CreatedAtAction(
            nameof(GetProductById),
            new { id = productFromDto.Id },
            response
        );
    }

    [HttpGet("{id}")]
    public IActionResult GetProductById(int id)
    {
        var product = _productService.GetProductById(id);

        if (product == null)

        {
            var newResponse = new ApiResponse<ProductResponseDto>
            {
                Success = false,
                Data = null,
                Errors = null,
                Message = "Ürün bulunamadı"
            };
            return NotFound(newResponse);
        }

        var newProduct = new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            CategoryId = product.CategoryId,
        };

        var response = new ApiResponse<ProductResponseDto>
        {
            Success = true,
            Data = newProduct,
            Errors = null,
            Message = "Ürün başarıyla getirildi."
        };
        return Ok(response);
    }
}