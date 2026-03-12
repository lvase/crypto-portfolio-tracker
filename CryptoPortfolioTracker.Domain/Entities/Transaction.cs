using System.ComponentModel.DataAnnotations.Schema;

namespace CryptoPortfolioTracker.Domain.Entities;

public class Transaction : BaseEntity
{
    public TransactionType TransactionType { get; set; }
    public decimal Quantity { get; set; }
    public decimal PriceAtTransaction { get; set; }
    public DateTime Timestamp { get; set; }

    public Guid WalletId { get; set; }
    public Guid CryptoAssetId { get; set; }
    [ForeignKey("WalletId")]
    public Wallet Wallet { get; set; }
    [ForeignKey("CryptoAssetId")]
    public CryptoAsset CryptoAsset { get; set; }

    public decimal TotalAmount => Quantity * PriceAtTransaction;
}