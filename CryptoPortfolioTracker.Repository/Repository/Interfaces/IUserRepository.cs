using CryptoPortfolioTracker.Domain.Entities;

namespace CryptoPortfolioTracker.Repository.Repository.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
}