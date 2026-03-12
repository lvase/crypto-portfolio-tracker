using CryptoPortfolioTracker.Domain.Entities;

namespace CryptoPortfolioTracker.Service.Interface;

public interface IPortfolioService
{
    Task<Portfolio?> GetByIdAsync(Guid portfolioId);
    Task<IEnumerable<Portfolio?>> GetByUserIdAsync(string userId);
    Task CreateAsync(Portfolio portfolio);
    Task UpdateAsync(Portfolio portfolio);
    Task DeleteAsync(Portfolio portfolio);
}
