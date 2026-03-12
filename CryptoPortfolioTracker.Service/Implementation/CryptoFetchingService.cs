using System.Net.Http.Json;
using CryptoPortfolioTracker.Domain.DTO;
using CryptoPortfolioTracker.Service.Interface;

namespace CryptoPortfolioTracker.Service.Implementation;

public class CryptoFetchingService : ICryptoFetchingService
{
    public async Task<IEnumerable<CoinMarketCryptoAssetDto>> FetchLatestCryptoData()
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("X-CMC_PRO_API_KEY", "905f1b1232474c19a6252184f6972a30");
        var response = await client.GetFromJsonAsync<CoinMarketResponse>("https://pro-api.coinmarketcap.com/v1/cryptocurrency/listings/latest");
        if (response == null)
            return Enumerable.Empty<CoinMarketCryptoAssetDto>();
        return response.Data;
    }
}