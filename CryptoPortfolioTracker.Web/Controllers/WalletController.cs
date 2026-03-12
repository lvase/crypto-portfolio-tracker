using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CryptoPortfolioTracker.Web.Controllers;

[Authorize]
public class WalletController : Controller
{
    private readonly IWalletService _walletService;
    private readonly IPortfolioService _portfolioService;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<WalletController> _logger;

    public WalletController(
        IWalletService walletService,
        IPortfolioService portfolioService,
        UserManager<User> userManager,
        ILogger<WalletController> logger)
    {
        _walletService = walletService;
        _portfolioService = portfolioService;
        _userManager = userManager;
        _logger = logger;
    }

    // GET: /Wallet/Index
    [HttpGet]
    public async Task<IActionResult> Index(Guid portfolioId)
    {
        var portfolio = await _portfolioService.GetByIdAsync(portfolioId);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        var wallets = await _walletService.GetByPortfolioIdAsync(portfolioId);
        ViewData["PortfolioId"] = portfolioId;
        ViewData["PortfolioName"] = portfolio.Name;
        return View(wallets);
    }

    // GET: /Wallet/Create
    [HttpGet]
    public IActionResult Create(Guid portfolioId)
    {
        ViewData["PortfolioId"] = portfolioId;
        return View();
    }

    // POST: /Wallet/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid portfolioId, string name)
    {
        var portfolio = await _portfolioService.GetByIdAsync(portfolioId);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("name", "Wallet name is required.");
            ViewData["PortfolioId"] = portfolioId;
            return View();
        }

        var wallet = new Wallet
        {
            Id = Guid.NewGuid(),
            Name = name,
            Portfolios = new List<Portfolio> { portfolio }
        };

        await _walletService.CreateAsync(wallet);
        _logger.LogInformation("Wallet '{WalletName}' created for portfolio {PortfolioId}", name, portfolioId);

        TempData["SuccessMessage"] = $"Wallet '{name}' created successfully!";
        return RedirectToAction(nameof(Index), new { portfolioId });
    }

    // GET: /Wallet/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(Guid id, Guid portfolioId)
    {
        var wallet = await _walletService.GetByIdAsync(id);
        if (wallet == null)
        {
            return NotFound();
        }

        var portfolio = await _portfolioService.GetByIdAsync(portfolioId);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        var walletAssets = new Dictionary<Guid, (string Symbol, string Name, decimal Quantity, decimal CurrentPrice)>();
        
        if (wallet.Transactions != null && wallet.Transactions.Any())
        {
            var groupedByAsset = wallet.Transactions.GroupBy(t => t.CryptoAssetId);
            
            foreach (var assetGroup in groupedByAsset)
            {
                var quantity = assetGroup
                    .Sum(t => t.TransactionType == Domain.Entities.TransactionType.Buy ? t.Quantity : -t.Quantity);
                
                quantity = Math.Max(0m, quantity);
                
                var asset = assetGroup.FirstOrDefault()?.CryptoAsset;
                if (asset != null && quantity > 0)
                {
                    walletAssets[assetGroup.Key] = (
                        asset.Symbol,
                        asset.Name,
                        quantity,
                        (decimal)asset.CurrentPrice
                    );
                }
            }
        }
        
        ViewData["WalletAssets"] = walletAssets;
        ViewData["PortfolioId"] = portfolioId;
        ViewData["PortfolioName"] = portfolio.Name;
        return View(wallet);
    }

    // GET: /Wallet/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, Guid portfolioId)
    {
        var wallet = await _walletService.GetByIdAsync(id);
        if (wallet == null)
        {
            return NotFound();
        }

        var portfolio = await _portfolioService.GetByIdAsync(portfolioId);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        ViewData["PortfolioId"] = portfolioId;
        ViewData["PortfolioName"] = portfolio.Name;
        return View(wallet);
    }

    // POST: /Wallet/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Guid portfolioId, string name)
    {
        var portfolio = await _portfolioService.GetByIdAsync(portfolioId);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("name", "Wallet name is required.");
            var walletError = await _walletService.GetByIdAsync(id);
            ViewData["PortfolioId"] = portfolioId;
            ViewData["PortfolioName"] = portfolio.Name;
            return View(walletError);
        }

        var wallet = await _walletService.GetByIdAsync(id);
        if (wallet == null)
        {
            return NotFound();
        }

        wallet.Name = name;
        await _walletService.UpdateAsync(wallet);
        _logger.LogInformation("Wallet {WalletId} updated by user {UserId}", id, userId);

        TempData["SuccessMessage"] = $"Wallet '{name}' updated successfully!";
        return RedirectToAction(nameof(Index), new { portfolioId });
    }

    // POST: /Wallet/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, Guid portfolioId)
    {
        var portfolio = await _portfolioService.GetByIdAsync(portfolioId);
        if (portfolio == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (portfolio.UserId != userId)
        {
            return Forbid();
        }

        var wallet = await _walletService.GetByIdAsync(id);
        if (wallet == null)
        {
            return NotFound();
        }

        await _walletService.DeleteAsync(wallet);
        _logger.LogInformation("Wallet {WalletId} deleted by user {UserId}", id, userId);

        TempData["SuccessMessage"] = "Wallet deleted successfully!";
        return RedirectToAction(nameof(Index), new { portfolioId });
    }
}
