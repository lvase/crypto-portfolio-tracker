using CryptoPortfolioTracker.Domain.Entities;

namespace CryptoPortfolioTracker.Service.Interface;

public interface IUserService
{
    Task<User?> GetByIdAsync(Guid id);
    Task CreateAsync(User user);
    Task UpdateAsync(User user);
}
