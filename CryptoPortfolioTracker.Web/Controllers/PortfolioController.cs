using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CryptoPortfolioTracker.Web.Controllers;

[Authorize]
public class PortfolioController : Controller
{
    private readonly IPortfolioService _portfolioService;
    private readonly ITransactionService _transactionService;
    private readonly IWalletService _walletService;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<PortfolioController> _logger;

    public PortfolioController(
        IPortfolioService portfolioService,
        ITransactionService transactionService,
        IWalletService walletService,
        UserManager<User> userManager,
        ILogger<PortfolioController> logger)
    {
        _portfolioService = portfolioService;
        _transactionService = transactionService;
        _walletService = walletService;
        _userManager = userManager;
        _logger = logger;
    }

    // GET: /Portfolio/Index
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login", new { area = "Identity" });
        }

        var portfolios = await _portfolioService.GetByUserIdAsync(userId);

        var portfolioTotals = new Dictionary<Guid, decimal>();
        foreach (var portfolio in portfolios)
        {
            var transactions = await _transactionService.GetByPortfolio(portfolio.Id);
            var total = transactions.Sum(t =>
                t.TransactionType == TransactionType.Buy ? t.TotalAmount : -t.TotalAmount);
            portfolioTotals[portfolio.Id] = total;
        }

        ViewData["PortfolioTotals"] = portfolioTotals;

        var firstPortfolio = portfolios.FirstOrDefault();
        if (firstPortfolio != null)
        {
            var transactions = await _transactionService.GetByPortfolio(firstPortfolio.Id);
            ViewData["Transactions"] = transactions;
            ViewData["PortfolioTotal"] = portfolioTotals[firstPortfolio.Id];
        }
        else
        {
            ViewData["PortfolioTotal"] = 0m;
        }

        return View(portfolios);
    }

    // GET: /Portfolio/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Portfolio/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("name", "Portfolio name is required.");
            return View();
        }

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login", new { area = "Identity" });
        }

        var portfolio = new Portfolio
        {
            Id = Guid.NewGuid(),
            Name = name,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _portfolioService.CreateAsync(portfolio);
        _logger.LogInformation("Portfolio '{PortfolioName}' created for user {UserId}", name, userId);

        TempData["SuccessMessage"] = $"Portfolio '{name}' created successfully!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Portfolio/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var portfolio = await _portfolioService.GetByIdAsync(id);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        var user = await _userManager.GetUserAsync(User);
        ViewData["UserBalance"] = user?.Balance ?? 0;

        var transactions = await _transactionService.GetByPortfolio(id);
        var investedAmount = transactions
            .Where(t => t.TransactionType == TransactionType.Buy)
            .Sum(t => t.TotalAmount);
        var withdrawnAmount = transactions
            .Where(t => t.TransactionType == TransactionType.Sell)
            .Sum(t => t.TotalAmount);
        var portfolioTotal = investedAmount - withdrawnAmount;

        ViewData["PortfolioTotal"] = portfolioTotal;
        ViewData["InvestedAmount"] = investedAmount;
        ViewData["WithdrawnAmount"] = withdrawnAmount;

        var totalAssets = transactions
            .Where(t => t.CryptoAsset != null)
            .Select(t => t.CryptoAssetId)
            .Distinct()
            .Count();
        ViewData["TotalAssets"] = totalAssets;

        var totalTransactions = transactions.Count();
        ViewData["TotalTransactions"] = totalTransactions;

        var bestPerformer = transactions
            .Where(t => t.CryptoAsset != null)
            .OrderByDescending(t => t.CryptoAsset.CurrentPrice)
            .FirstOrDefault();
        
        if (bestPerformer?.CryptoAsset != null)
        {
            ViewData["BestPerformerName"] = $"{bestPerformer.CryptoAsset.Name} ({bestPerformer.CryptoAsset.Symbol})";
            ViewData["BestPerformerPrice"] = bestPerformer.CryptoAsset.CurrentPrice;
        }
        else
        {
            ViewData["BestPerformerName"] = "-";
            ViewData["BestPerformerPrice"] = 0m;
        }

        var wallets = await _walletService.GetByPortfolioIdAsync(id);
        ViewData["Wallets"] = wallets;

        return View(portfolio);
    }

    // GET: /Portfolio/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var portfolio = await _portfolioService.GetByIdAsync(id);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        return View(portfolio);
    }

    // POST: /Portfolio/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("name", "Portfolio name is required.");
            var portfolioError = await _portfolioService.GetByIdAsync(id);
            return View(portfolioError);
        }

        var portfolio = await _portfolioService.GetByIdAsync(id);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        portfolio.Name = name;
        await _portfolioService.UpdateAsync(portfolio);
        _logger.LogInformation("Portfolio {PortfolioId} updated by user {UserId}", id, userId);

        TempData["SuccessMessage"] = $"Portfolio '{name}' updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Portfolio/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var portfolio = await _portfolioService.GetByIdAsync(id);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        await _portfolioService.DeleteAsync(portfolio);
        _logger.LogInformation("Portfolio {PortfolioId} deleted by user {UserId}", id, userId);

        TempData["SuccessMessage"] = "Portfolio deleted successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Portfolio/SetDefault/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefault(Guid id)
    {
        var portfolio = await _portfolioService.GetByIdAsync(id);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        TempData["SuccessMessage"] = $"'{portfolio.Name}' set as default portfolio!";
        return RedirectToAction(nameof(Index));
    }
}
