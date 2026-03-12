using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Repository.Repository.Interfaces;
using CryptoPortfolioTracker.Service.Interface;

namespace CryptoPortfolioTracker.Service.Implementation;

public class PortfolioService : IPortfolioService
{
    private readonly IPortfolioRepository _portfolioRepository;

    public PortfolioService(IPortfolioRepository portfolioRepository)
    {
        _portfolioRepository = portfolioRepository;
    }

    public Task<Portfolio?> GetByIdAsync(Guid portfolioId)
    {
        return _portfolioRepository.GetByIdAsync(portfolioId);
    }

    public Task<IEnumerable<Portfolio?>> GetByUserIdAsync(string userId)
    {
        return _portfolioRepository.GetByUserIdAsync(userId);
    }

    public Task CreateAsync(Portfolio portfolio)
    {
        return _portfolioRepository.AddAsync(portfolio);
    }

    public Task UpdateAsync(Portfolio portfolio)
    {
        return _portfolioRepository.Update(portfolio);
    }

    public Task DeleteAsync(Portfolio portfolio)
    {
        return _portfolioRepository.Delete(portfolio);
    }
}
