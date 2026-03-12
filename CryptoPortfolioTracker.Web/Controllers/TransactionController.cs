using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CryptoPortfolioTracker.Web.Controllers;

[Authorize]
public class TransactionController : Controller
{
    private readonly ITransactionService _transactionService;
    private readonly IPortfolioService _portfolioService;
    private readonly IWalletService _walletService;
    private readonly ICryptoAssetService _cryptoAssetService;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<TransactionController> _logger;

    public TransactionController(
        ITransactionService transactionService,
        IPortfolioService portfolioService,
        IWalletService walletService,
        ICryptoAssetService cryptoAssetService,
        UserManager<User> userManager,
        ILogger<TransactionController> logger)
    {
        _transactionService = transactionService;
        _portfolioService = portfolioService;
        _walletService = walletService;
        _cryptoAssetService = cryptoAssetService;
        _userManager = userManager;
        _logger = logger;
    }

    // GET: /Transaction/Index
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

        var transactions = await _transactionService.GetByPortfolio(portfolioId);
        ViewData["PortfolioId"] = portfolioId;
        ViewData["PortfolioName"] = portfolio.Name;
        return View(transactions);
    }

    // GET: /Transaction/Create
    [HttpGet]
    public async Task<IActionResult> Create(Guid portfolioId, Guid? walletId = null)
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
        var cryptoAssets = await _cryptoAssetService.FindAllAsync();
        ViewData["PortfolioId"] = portfolioId;
        ViewData["PortfolioName"] = portfolio.Name;
        ViewData["Wallets"] = wallets.ToList();
        ViewData["CryptoAssets"] = cryptoAssets.ToList();
        ViewData["SelectedWalletId"] = walletId;

        return View();
    }

    // POST: /Transaction/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Guid portfolioId,
        Guid walletId,
        int transactionType,
        Guid cryptoAssetId,
        decimal quantity,
        decimal priceAtTransaction)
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

        var wallet = await _walletService.GetByIdAsync(walletId);
        if (wallet == null || !wallet.Portfolios.Any(p => p.Id == portfolioId))
        {
            ModelState.AddModelError("", "Invalid wallet selected.");
            var wallets = await _walletService.GetByPortfolioIdAsync(portfolioId);
            var cryptoAssets = await _cryptoAssetService.FindAllAsync();
            ViewData["PortfolioId"] = portfolioId;
            ViewData["PortfolioName"] = portfolio.Name;
            ViewData["Wallets"] = wallets.ToList();
            ViewData["CryptoAssets"] = cryptoAssets.ToList();
            return View();
        }

        if (quantity <= 0 || priceAtTransaction <= 0)
        {
            ModelState.AddModelError("", "Quantity and price must be greater than 0.");
            var wallets = await _walletService.GetByPortfolioIdAsync(portfolioId);
            var cryptoAssets = await _cryptoAssetService.FindAllAsync();
            ViewData["PortfolioId"] = portfolioId;
            ViewData["PortfolioName"] = portfolio.Name;
            ViewData["Wallets"] = wallets.ToList();
            ViewData["CryptoAssets"] = cryptoAssets.ToList();
            return View();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        _logger.LogInformation("Raw values - Quantity={Quantity}, PriceAtTransaction={PriceAtTransaction}, UserBalance={Balance}", quantity, priceAtTransaction, user.Balance);
        
        decimal adjustedPrice = priceAtTransaction;
        if (adjustedPrice > 100000m)
        {
            _logger.LogWarning("Price suspiciously high: {Price}, dividing by 100", adjustedPrice);
            adjustedPrice = Math.Round(adjustedPrice / 100m, 8, MidpointRounding.AwayFromZero);
        }
        
        var totalAmount = (double)(quantity * adjustedPrice);
        var transactionTypeEnum = (TransactionType)transactionType;

        _logger.LogInformation("Transaction calculation: Quantity={Quantity}, OriginalPrice={OriginalPrice}, AdjustedPrice={AdjustedPrice}, Total={Total}, UserBalance={Balance}", quantity, priceAtTransaction, adjustedPrice, totalAmount, user.Balance);

        if (transactionTypeEnum == TransactionType.Sell)
        {
            var existingTransactions = await _transactionService.GetByWallet(walletId);
            var ownedQuantity = existingTransactions
                .Where(t => t.CryptoAssetId == cryptoAssetId)
                .Sum(t => t.TransactionType == TransactionType.Buy ? t.Quantity : -t.Quantity);

            ownedQuantity = Math.Max(0m, ownedQuantity);

            if (quantity > ownedQuantity)
            {
                ModelState.AddModelError("", $"Insufficient holdings in this wallet. You only own {ownedQuantity:0.########}.");
                var wallets = await _walletService.GetByPortfolioIdAsync(portfolioId);
                var cryptoAssets = await _cryptoAssetService.FindAllAsync();
                ViewData["PortfolioId"] = portfolioId;
                ViewData["PortfolioName"] = portfolio.Name;
                ViewData["Wallets"] = wallets.ToList();
                ViewData["CryptoAssets"] = cryptoAssets.ToList();
                return View();
            }
        }

        if (transactionTypeEnum == TransactionType.Buy)
        {
            if (user.Balance < totalAmount)
            {
                ModelState.AddModelError("", $"Insufficient balance. You need ${totalAmount:F2} but only have ${user.Balance:F2}.");
                var wallets = await _walletService.GetByPortfolioIdAsync(portfolioId);
                var cryptoAssets = await _cryptoAssetService.FindAllAsync();
                ViewData["PortfolioId"] = portfolioId;
                ViewData["PortfolioName"] = portfolio.Name;
                ViewData["Wallets"] = wallets.ToList();
                ViewData["CryptoAssets"] = cryptoAssets.ToList();
                return View();
            }

            user.Balance -= totalAmount;
        }
        else if (transactionTypeEnum == TransactionType.Sell)
        {
            user.Balance += totalAmount;
        }

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            ModelState.AddModelError("", "Failed to process transaction. Please try again.");
            return View();
        }

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            TransactionType = transactionTypeEnum,
            Quantity = quantity,
            PriceAtTransaction = adjustedPrice,
            Timestamp = DateTime.UtcNow,
            WalletId = walletId,
            CryptoAssetId = cryptoAssetId
        };

        await _transactionService.CreateTransaction(transaction);
        _logger.LogInformation("Transaction created for wallet {WalletId} by user {UserId}. Type: {Type}, Amount: {Amount}, New Balance: {Balance}", walletId, userId, transactionTypeEnum, totalAmount, user.Balance);

        TempData["SuccessMessage"] = "Transaction created successfully!";
        return RedirectToAction(nameof(Index), new { portfolioId });
    }
}
