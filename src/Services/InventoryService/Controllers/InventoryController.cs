using InventoryService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Controllers;

[ApiController]
[Route("api/[controller]")]

public class InventoryController : ControllerBase
{
    private readonly InventoryDbContext _dbContext;

    public InventoryController(
        InventoryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetInventory()
    {
        var inventory = await _dbContext
            .Inventories
            .ToListAsync();

        return Ok(inventory);
    }

    [HttpGet("{productId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByProductId(
    int productId)
    {
        var inventory =
            await _dbContext.Inventories
            .FirstOrDefaultAsync(
                x => x.ProductId == productId);

        if (inventory == null)
            return NotFound();

        return Ok(inventory);
    }
}