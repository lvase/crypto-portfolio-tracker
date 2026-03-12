
using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Repository.Repository.Interfaces;
using CryptoPortfolioTracker.Service.Interface;

namespace CryptoPortfolioTracker.Service.Implementation;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repository;

    public TransactionService(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateTransaction(Transaction transaction)
    {
        await _repository.AddAsync(transaction);
    }

    public async Task UpdateTransaction(Transaction transaction)
    {
        await _repository.Update(transaction);
    }

    public async Task<IEnumerable<Transaction>> GetByWallet(Guid walletId)
    {
        return await _repository.GetByWalletAsync(walletId);
    }

    public async Task<IEnumerable<Transaction>> GetByPortfolio(Guid portfolioId)
    {
        return await _repository.GetByPortfolioAsync(portfolioId);
    }
}