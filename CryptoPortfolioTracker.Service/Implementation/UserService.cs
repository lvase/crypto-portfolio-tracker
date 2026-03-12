using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Repository.Repository.Interfaces;
using CryptoPortfolioTracker.Service.Interface;

namespace CryptoPortfolioTracker.Service.Implementation;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<User?> GetByIdAsync(Guid id)
    {
        return _userRepository.GetByIdAsync(id);
    }

    public Task CreateAsync(User user)
    {
        return _userRepository.AddAsync(user);
    }

    public Task UpdateAsync(User user)
    {
        return _userRepository.UpdateAsync(user);
    }
}
