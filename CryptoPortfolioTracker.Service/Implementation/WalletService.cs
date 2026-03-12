using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Repository.Repository.Interfaces;
using CryptoPortfolioTracker.Service.Interface;

namespace CryptoPortfolioTracker.Service.Implementation;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;

    public WalletService(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public Task<Wallet?> GetByIdAsync(Guid walletId)
    {
        return _walletRepository.GetByIdAsync(walletId);
    }

    public Task<Wallet?> GetByPortfolioAndAssetAsync(Guid portfolioId, Guid cryptoAssetId)
    {
        return _walletRepository.GetByPortfolioAndAssetAsync(portfolioId, cryptoAssetId);
    }

    public Task<IEnumerable<Wallet?>> GetByPortfolioIdAsync(Guid portfolioId)
    {
        return _walletRepository.GetByPortfolioIdAsync(portfolioId);
    }

    public Task CreateAsync(Wallet wallet)
    {
        return _walletRepository.AddAsync(wallet);
    }

    public Task UpdateAsync(Wallet wallet)
    {
        return _walletRepository.UpdateAsync(wallet);
    }

    public Task DeleteAsync(Wallet wallet)
    {
        return _walletRepository.DeleteAsync(wallet);
    }
}
