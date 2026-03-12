using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Domain.DTO;

namespace CryptoPortfolioTracker.Service.Interface;

public interface ICryptoAssetService
{
    Task<IEnumerable<CryptoAsset>> FindAllAsync();
    Task<CryptoAsset?> FindByIdAsync(Guid cryptoAssetId);
    Task CreateAsync(CryptoAsset cryptoAsset);
    void Update(CryptoAsset cryptoAsset);
    void Delete(CryptoAsset cryptoAsset);
    Task UpdateFromApiAsync(IEnumerable<CoinMarketCryptoAssetDto> apiAssets);
}

