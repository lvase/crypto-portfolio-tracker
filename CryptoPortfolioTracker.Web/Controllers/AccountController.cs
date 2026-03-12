using Microsoft.AspNetCore.Mvc;

namespace CryptoPortfolioTracker.Web.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl });
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        return RedirectToPage("/Account/Register", new { area = "Identity", returnUrl });
    }

    [HttpGet]
    public IActionResult Manage()
    {
        return RedirectToPage("/Account/Manage", new { area = "Identity" });
    }
}
