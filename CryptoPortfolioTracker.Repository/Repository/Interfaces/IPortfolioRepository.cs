using CryptoPortfolioTracker.Domain.Entities;

namespace CryptoPortfolioTracker.Repository.Repository.Interfaces;

public interface IPortfolioRepository
{ 
    Task<Portfolio?> GetByIdAsync(Guid portfolioId);
    Task<IEnumerable<Portfolio?>> GetByUserIdAsync(string userId);
    Task AddAsync(Portfolio portfolio);
    Task Update(Portfolio portfolio);
    Task Delete(Portfolio portfolio);
}