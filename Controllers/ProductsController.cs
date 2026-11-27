using CommerceAPI.Api.Interfaces;
using CommerceAPI.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CommerceAPI.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }


    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(_productService.GetProducts());
    }

    [HttpPost]
    public IActionResult CreateProduct([FromBody] Product product)
    {
        var createdProduct = _productService.CreateProduct(product);

        return CreatedAtAction(
            nameof(GetProductById),
            new { id = createdProduct.Id },
            createdProduct
        );
    }

    [HttpGet("{id}")]
    public IActionResult GetProductById(int id)
    {
        var product = _productService.GetProductById(id);

        if (product == null)

        {
            return NotFound("Ürün bulunamadı.");
        }

        return Ok(product);
    }

    [HttpGet("message")]
    public IActionResult GetMessage()
    {
        return Ok(_productService.GetMessage());
    }

    [HttpGet("instance")]
    public IActionResult GetInstance()

    {
        return Ok(_productService.InstanceId);
    }
}