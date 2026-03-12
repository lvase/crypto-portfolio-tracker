using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Repository.Data;
using CryptoPortfolioTracker.Repository.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CryptoPortfolioTracker.Repository.Repository.Implementation;

public class PortfolioRepository : IPortfolioRepository
{
    private readonly ApplicationDbContext _context;

    public PortfolioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Portfolio?> GetByIdAsync(Guid portfolioId)
    {
        return await _context.Portfolio.FindAsync(portfolioId);
    }

    public async Task<IEnumerable<Portfolio?>> GetByUserIdAsync(string userId)
    {
        return await _context.Portfolio.Where(p => p.UserId == userId).ToListAsync();
    }

    public async Task AddAsync(Portfolio portfolio)
    {
        await _context.Portfolio.AddAsync(portfolio);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Portfolio portfolio)
    {
        _context.Portfolio.Update(portfolio);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(Portfolio portfolio)
    {
        _context.Portfolio.Remove(portfolio);
        await _context.SaveChangesAsync();
    }
}