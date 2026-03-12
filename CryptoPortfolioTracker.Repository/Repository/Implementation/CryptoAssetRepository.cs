using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Repository.Data;
using CryptoPortfolioTracker.Repository.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CryptoPortfolioTracker.Repository.Repository.Implementation;

public class CryptoAssetRepository : ICryptoAssetRepository
{
    private readonly ApplicationDbContext _context;

    public CryptoAssetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CryptoAsset>> GetAll()
    {
        return await _context.CryptoAsset.ToListAsync();
    }

    public async Task<CryptoAsset?> GetByIdAsync(Guid cryptoAssetId)
    {
        return await _context.CryptoAsset.FindAsync(cryptoAssetId);
    }

    public async Task<CryptoAsset?> GetBySymbolAsync(string symbol)
    {
        return await _context.CryptoAsset.FirstOrDefaultAsync(ca => ca.Symbol == symbol);
    }

    public async Task AddAsync(CryptoAsset cryptoAsset)
    {
        await _context.CryptoAsset.AddAsync(cryptoAsset);
        await _context.SaveChangesAsync();
    }

    public async Task Update(CryptoAsset cryptoAsset)
    {
        _context.CryptoAsset.Update(cryptoAsset);
        await _context.SaveChangesAsync();
        
    }

    public async Task Delete(CryptoAsset cryptoAsset)
    {
        _context.CryptoAsset.Remove(cryptoAsset);
        await _context.SaveChangesAsync();
    }
}