using CatalogService.Data;
using CatalogService.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using CatalogService.Events;
using CatalogService.Services;

namespace CatalogService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly CatalogDbContext _dbContext;
    private readonly RabbitMQPublisher _publisher;

    public ProductsController(CatalogDbContext dbContext, RabbitMQPublisher publisher)
    {
        _dbContext = dbContext;
        _publisher = publisher;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _dbContext.Products.ToListAsync();

        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(Product product)
    {
        _dbContext.Products.Add(product);

        await _dbContext.SaveChangesAsync();

        await _publisher.PublishProductCreatedAsync(
    new ProductCreatedEvent
    {
        ProductId = product.Id,
        Name = product.Name,
        Price = product.Price
    });

        return Ok(product);
    }
}