using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCApp.Services;

namespace MVCApp.Controllers;

[Authorize]
public class ProductsController : Controller
{
    private readonly CatalogServiceClient _catalogServiceClient;

    public ProductsController(CatalogServiceClient catalogServiceClient)
    {
        _catalogServiceClient = catalogServiceClient;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _catalogServiceClient.GetProductsAsync();

        return View(products);
    }
}