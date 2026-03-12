using Microsoft.AspNetCore.Identity;

namespace CryptoPortfolioTracker.Domain.Entities;

public class User : IdentityUser
{
    public string Username { get; set; } = String.Empty;
    public string Email { get; set; } = String.Empty;
    public DateTime CreatedAt { get; set; }
    public double Balance { get; set; }

    public ICollection<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
}