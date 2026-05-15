using Microsoft.AspNetCore.Mvc;
using MVCApp.Models;
using MVCApp.Services;

namespace MVCApp.Controllers;

public class AccountController : Controller
{
    private readonly IdentityServiceClient _identityServiceClient;

    public AccountController(
        IdentityServiceClient identityServiceClient)
    {
        _identityServiceClient = identityServiceClient;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        var result = await _identityServiceClient.LoginAsync(model);

        if (result == null)
        {
            ViewBag.Error = "Invalid credentials";

            return View();
        }

        HttpContext.Session.SetString(
            "JWToken",
            result.Token);

        return RedirectToAction(
            "Index",
            "Products");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();

        return RedirectToAction("Login");
    }
}