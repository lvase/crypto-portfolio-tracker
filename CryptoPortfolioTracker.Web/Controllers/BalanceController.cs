using CryptoPortfolioTracker.Domain;
using CryptoPortfolioTracker.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace CryptoPortfolioTracker.Web.Controllers;

[Authorize]
public class BalanceController : Controller
{
    private readonly StripeSettings _stripeSettings;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<BalanceController> _logger;

    public BalanceController(
        IOptions<StripeSettings> stripeSettings,
        UserManager<User> userManager,
        ILogger<BalanceController> logger)
    {
        _stripeSettings = stripeSettings.Value;
        _userManager = userManager;
        _logger = logger;
    }

    // GET: /Balance/AddFunds
    [HttpGet]
    public async Task<IActionResult> AddFunds()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        ViewData["PublishableKey"] = _stripeSettings.PublishableKey;
        ViewData["CurrentBalance"] = user.Balance;
        return View();
    }

    // POST: /Balance/AddFunds
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFunds(decimal amount)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        if (amount <= 0)
        {
            ModelState.AddModelError("amount", "Amount must be greater than 0.");
            ViewData["CurrentBalance"] = user.Balance;
            return View();
        }

        user.Balance += (double)amount;
        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Failed to add funds. Please try again.");
            ViewData["CurrentBalance"] = user.Balance;
            return View();
        }


        _logger.LogInformation("User {UserId} added ${Amount} to balance. New balance: ${NewBalance}", user.Id, amount,
            user.Balance);
        TempData["SuccessMessage"] = $"Successfully added ${amount:F2} to your account!";
        return RedirectToAction("Index", "Portfolio");
    }

    // GET: /Balance/History
    [HttpGet]
    public async Task<IActionResult> History()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        ViewData["Balance"] = user.Balance;
        ViewData["CreatedAt"] = user.CreatedAt;
        return View();
    }

    // POST: /Balance/CreateCheckoutSession
    [HttpPost]
    public async Task<IActionResult> CreateCheckoutSession([FromBody] decimal amount)
    {
        if (amount <= 0)
        {
            return BadRequest(new { error = "Amount must be greater than 0" });
        }

        try
        {
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;

            var domain = $"{Request.Scheme}://{Request.Host}";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "Add Funds to Crypto Portfolio Tracker",
                                Description = $"Adding ${amount:F2} to your trading account"
                            },
                            UnitAmount = (long)(amount * 100) // Convert to cents
                        },
                        Quantity = 1
                    }
                },
                Mode = "payment",
                SuccessUrl = domain + $"/Balance/AddFundsSuccess?session_id={{CHECKOUT_SESSION_ID}}&amount={amount}",
                CancelUrl = domain + "/Balance/AddFunds"
            };

            var service = new SessionService();
            Session session = await service.CreateAsync(options);

            _logger.LogInformation("Stripe checkout session created: {SessionId} for amount: ${Amount}", session.Id, amount);

            return Ok(new { sessionId = session.Id, url = session.Url });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Stripe checkout session");
            return BadRequest(new { error = "Failed to create checkout session" });
        }
    }

    // GET: /Balance/AddFundsSuccess
    [HttpGet]
    public async Task<IActionResult> AddFundsSuccess(string session_id, decimal amount)
    {
        if (string.IsNullOrEmpty(session_id) || amount <= 0)
        {
            return RedirectToAction("AddFunds");
        }

        try
        {
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;

            var service = new SessionService();
            var session = await service.GetAsync(session_id);

            if (session.PaymentStatus == "paid")
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return Unauthorized();
                }

                user.Balance += (double)amount;
                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User {UserId} successfully added ${Amount} to balance via Stripe. New balance: ${NewBalance}", user.Id, amount, user.Balance);
                    TempData["SuccessMessage"] = $"Successfully added ${amount:F2} to your account!";
                    return RedirectToAction("Index", "Portfolio");
                }
            }

            return RedirectToAction("AddFunds");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing successful payment");
            return RedirectToAction("AddFunds");
        }
    }
}
