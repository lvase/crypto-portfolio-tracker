using CryptoPortfolioTracker.Domain.Entities;

namespace CryptoPortfolioTracker.Repository.Repository.Interfaces;

public interface ICryptoAssetRepository
{
    Task<IEnumerable<CryptoAsset>> GetAll();
    Task<CryptoAsset?> GetByIdAsync(Guid cryptoAssetId);
    Task<CryptoAsset?> GetBySymbolAsync(string symbol);
    Task AddAsync(CryptoAsset cryptoAsset);
    Task Update(CryptoAsset cryptoAsset);
    Task Delete(CryptoAsset cryptoAsset);
}

