namespace CryptoPortfolioTracker.Domain.DTO;

public class CoinMarketCryptoAssetDto
{
    public string Name { get; set; }
    public string Symbol { get; set; }
    public CoinMarketQuote Quote { get; set; }
}