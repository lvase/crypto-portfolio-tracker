using CryptoPortfolioTracker.Domain.Entities;

namespace CryptoPortfolioTracker.Repository.Repository.Interfaces;


public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);
    Task Update(Transaction transaction);
    Task<IEnumerable<Transaction>> GetByWalletAsync(Guid walletId);
    Task<IEnumerable<Transaction>> GetByPortfolioAsync(Guid portfolioId);
}