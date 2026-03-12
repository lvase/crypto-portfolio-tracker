using CryptoPortfolioTracker.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace CryptoPortfolioTracker.Web.Controllers;

[Route("[controller]")]
public class CryptoAssetController : Controller
{
    private readonly ICryptoFetchingService _cryptoFetchingService;
    private readonly ICryptoAssetService _cryptoAssetService;
    private readonly ILogger<CryptoAssetController> _logger;

    public CryptoAssetController(
        ICryptoFetchingService cryptoFetchingService,
        ICryptoAssetService cryptoAssetService,
        ILogger<CryptoAssetController> logger)
    {
        _cryptoFetchingService = cryptoFetchingService;
        _cryptoAssetService = cryptoAssetService;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var fetchedCryptoAssets = await _cryptoFetchingService.FetchLatestCryptoData();
        return View(fetchedCryptoAssets);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateAssets()
    {
        try
        {
            var apiAssets = await _cryptoFetchingService.FetchLatestCryptoData();
            await _cryptoAssetService.UpdateFromApiAsync(apiAssets);
            _logger.LogInformation("Crypto assets updated successfully from API");
            TempData["SuccessMessage"] = "Crypto assets updated successfully!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating crypto assets from API");
            TempData["ErrorMessage"] = "Failed to update crypto assets. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }
}

