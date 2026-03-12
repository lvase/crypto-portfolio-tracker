using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Repository.Data;
using CryptoPortfolioTracker.Repository.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CryptoPortfolioTracker.Repository.Repository.Implementation;

public class WalletRepository : IWalletRepository
{
    private readonly ApplicationDbContext _context;

    public WalletRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Wallet?> GetByIdAsync(Guid walletId)
    {
        return _context.Wallet
            .Include(w => w.Transactions)
                .ThenInclude(t => t.CryptoAsset)
            .Include(w => w.Portfolios)
            .FirstOrDefaultAsync(w => w.Id == walletId);
    }

    public Task<Wallet?> GetByPortfolioAndAssetAsync(Guid portfolioId, Guid cryptoAssetId)
    {
        return _context.Wallet
            .Where(w => w.Portfolios.Any(p => p.Id == portfolioId))
            .Where(w => w.Transactions.Any(t => t.CryptoAssetId == cryptoAssetId))
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Wallet?>> GetByPortfolioIdAsync(Guid portfolioId)
    {
        return await _context.Wallet
            .Include(w => w.Portfolios)
            .Where(w => w.Portfolios.Any(p => p.Id == portfolioId))
            .ToListAsync();
    }

    public async Task AddAsync(Wallet wallet)
    {
        _context.Wallet.Add(wallet);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Wallet wallet)
    {
        _context.Wallet.Update(wallet);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Wallet wallet)
    {
        _context.Wallet.Remove(wallet);
        await _context.SaveChangesAsync();
    }
}

