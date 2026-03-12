using Microsoft.AspNetCore.Mvc;
using CryptoPortfolioTracker.Service.Interface;

namespace CryptoPortfolioTracker.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICryptoFetchingService _cryptoFetchingService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ICryptoFetchingService cryptoFetchingService, ILogger<HomeController> logger)
    {
        _cryptoFetchingService = cryptoFetchingService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var apiAssets = await _cryptoFetchingService.FetchLatestCryptoData();
            var mostExpensiveAsset = apiAssets.OrderByDescending(a => a.Quote.USD.Price).FirstOrDefault();
            
            if (mostExpensiveAsset != null)
            {
                ViewData["MostExpensiveAsset"] = mostExpensiveAsset;
                
                var chartData = new
                {
                    periods = new[] { "1h", "1d", "7d", "30d", "60d", "90d" },
                    changes = new double[]
                    {
                        mostExpensiveAsset.Quote.USD.PercentChangeLastHour,
                        mostExpensiveAsset.Quote.USD.PercentChange,
                        mostExpensiveAsset.Quote.USD.PercentChangeLastWeek,
                        mostExpensiveAsset.Quote.USD.PercentChangeLastMonth,
                        mostExpensiveAsset.Quote.USD.PercentChangeLastTwoMonths,
                        mostExpensiveAsset.Quote.USD.PercentChangeLastThreeMonths
                    }
                };
                ViewData["ChartData"] = chartData;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching crypto assets from API for home page");
        }
        
        return View();
    }

}