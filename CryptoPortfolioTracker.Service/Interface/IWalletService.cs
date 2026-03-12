using CryptoPortfolioTracker.Domain.Entities;

namespace CryptoPortfolioTracker.Service.Interface;

public interface IWalletService
{
    Task<Wallet?> GetByIdAsync(Guid walletId);
    Task<Wallet?> GetByPortfolioAndAssetAsync(Guid portfolioId, Guid cryptoAssetId);
    Task<IEnumerable<Wallet?>> GetByPortfolioIdAsync(Guid portfolioId);
    Task CreateAsync(Wallet wallet);
    Task UpdateAsync(Wallet wallet);
    Task DeleteAsync(Wallet wallet);
}
