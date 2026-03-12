using CryptoPortfolioTracker.Domain.DTO;

namespace CryptoPortfolioTracker.Service.Interface;

public interface ICryptoFetchingService
{
    Task<IEnumerable<CoinMarketCryptoAssetDto>> FetchLatestCryptoData();
}