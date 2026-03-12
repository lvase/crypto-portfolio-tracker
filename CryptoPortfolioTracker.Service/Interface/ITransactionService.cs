

using CryptoPortfolioTracker.Domain.Entities;

namespace CryptoPortfolioTracker.Service.Interface;

public interface ITransactionService
{
    Task CreateTransaction(Transaction transaction);
    Task UpdateTransaction(Transaction transaction);
    Task<IEnumerable<Transaction>> GetByWallet(Guid walletId);
    Task<IEnumerable<Transaction>> GetByPortfolio(Guid portfolioId);
}