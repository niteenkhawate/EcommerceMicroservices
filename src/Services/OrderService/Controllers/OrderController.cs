using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Abstractions;
using OrderService.Data;
using OrderService.Events;
using OrderService.Models;
using Polly.Timeout;
using OrderService.Telemetry;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly OrderDbContext _dbContext;
    private readonly IEventBus _eventBus;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<OrderController> _logger;

    public OrderController(
        OrderDbContext dbContext,
        IEventBus eventBus,
        IHttpClientFactory httpClientFactory,
        ILogger<OrderController> logger)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateOrderRequest request)
    {
        try
        {
            using var activity = DiagnosticsConfig.ActivitySource
                                .StartActivity("CreateOrder");

            activity?.SetTag(
                "product.id",
                request.ProductId);

            activity?.SetTag(
                "order.quantity",
                request.Quantity);

            activity?.SetTag(
                "service.name",
                "OrderService");

            var client = _httpClientFactory
                .CreateClient("inventory");

            var inventory =
                await client.GetFromJsonAsync<InventoryResponse>(
                    $"https+http://inventoryservice/api/inventory/{request.ProductId}");

            if (inventory == null)
            {
                return NotFound(
                    "Inventory not found");
            }

            if (inventory.Quantity < request.Quantity)
            {
                return BadRequest(
                    "Insufficient stock");
            }
        }
        catch (Polly.Timeout.TimeoutRejectedException)
        {
            return StatusCode(
                503,
                "Inventory service is unavailable. Please try again later.");
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                503,
                "Inventory service unavailable.");
        }

        var order = new Order
        {
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            CreatedOn = DateTime.UtcNow
        };

        _dbContext.Orders.Add(order);

        await _dbContext.SaveChangesAsync();

        await _eventBus.PublishAsync(
    new OrderCreatedEvent
    {
        ProductId = order.ProductId,
        Quantity = order.Quantity
    });

        return Ok(order);
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _dbContext
            .Orders
            .OrderByDescending(x => x.CreatedOn)
            .ToListAsync();

        return Ok(orders);
    }
}