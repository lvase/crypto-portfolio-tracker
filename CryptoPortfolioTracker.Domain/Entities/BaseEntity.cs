using System.ComponentModel.DataAnnotations;

namespace CryptoPortfolioTracker.Domain.Entities;

public class BaseEntity
{
    [Key]
    public Guid Id { get; set; }
}