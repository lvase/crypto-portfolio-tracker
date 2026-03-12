using System.ComponentModel.DataAnnotations.Schema;

namespace CryptoPortfolioTracker.Domain.Entities;

public class Wallet : BaseEntity
{
    public string Name { get; set; }
    public ICollection<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

