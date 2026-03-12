using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Repository.Data;
using CryptoPortfolioTracker.Repository.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CryptoPortfolioTracker.Repository.Repository.Implementation;

public class TransactionRepository : ITransactionRepository
{
    private readonly ApplicationDbContext _context;
    
    public TransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task AddAsync(Transaction transaction)
    {
        await _context.Transaction.AddAsync(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Transaction transaction)
    {
        _context.Transaction.Update(transaction);
        await _context.SaveChangesAsync();
        
    }

    public async Task<IEnumerable<Transaction>> GetByWalletAsync(Guid walletId)
    {
        return await _context.Transaction
            .Include(t => t.CryptoAsset)
            .Where(t => t.WalletId == walletId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByPortfolioAsync(Guid portfolioId)
    {
        return await _context.Transaction
            .Include(t => t.CryptoAsset)
            .Include(t => t.Wallet)
            .Where(t => t.Wallet.Portfolios.Any(p => p.Id == portfolioId))
            .ToListAsync();
    }
}