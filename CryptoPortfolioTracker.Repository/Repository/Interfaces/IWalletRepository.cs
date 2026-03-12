using CryptoPortfolioTracker.Domain.Entities;

namespace CryptoPortfolioTracker.Repository.Repository.Interfaces;

public interface IWalletRepository
{
    Task<Wallet?> GetByIdAsync(Guid walletId);
    Task<Wallet?> GetByPortfolioAndAssetAsync(Guid portfolioId, Guid cryptoAssetId);
    Task<IEnumerable<Wallet?>> GetByPortfolioIdAsync(Guid portfolioId);
    Task AddAsync(Wallet wallet);
    Task UpdateAsync(Wallet wallet);
    Task DeleteAsync(Wallet wallet);
}

