using System.ComponentModel.DataAnnotations;

namespace CryptoPortfolioTracker.Domain.Entities;

public class CryptoAsset : BaseEntity
{
    public string Symbol { get; set; } =  string.Empty;
    public string Name { get; set; } = string.Empty;
    public string IconURL { get; set; } = string.Empty;
    public double CurrentPrice { get; set; }
    
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}