using CatalogService.Abstractions;
using CatalogService.Data;
using CatalogService.Entities;
using CatalogService.Events;
using CatalogService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed; 
using System.Text.Json;

namespace CatalogService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly CatalogDbContext _dbContext;
    private readonly IEventBus _eventBus;
    private readonly IDistributedCache _cache;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
    CatalogDbContext dbContext,
    IEventBus eventBus,
    IDistributedCache cache,
    ILogger<ProductsController> logger)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
        _cache = cache;
        _logger = logger;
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

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cacheKey = $"product-{id}";

        var cachedProduct =
            await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedProduct))
        {
            _logger.LogInformation("Returned from Redis");

            return Ok(
                JsonSerializer.Deserialize<Product>(
                    cachedProduct));
        }

        var product =
            await _dbContext.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        await _cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(product),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(10)
            });

        _logger.LogInformation("Returned from Database");

        return Ok(product);
    }
}