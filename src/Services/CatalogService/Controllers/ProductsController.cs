using CatalogService.Abstractions;
using CatalogService.Data;
using CatalogService.Entities;
using CatalogService.Events;
using CatalogService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly CatalogDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public ProductsController(
    CatalogDbContext dbContext,
    IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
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

        await _eventBus.PublishAsync(
     new ProductCreatedEvent
     {
         ProductId = product.Id,
         Name = product.Name,
         Price = product.Price
     });

        return Ok(product);
    }
}