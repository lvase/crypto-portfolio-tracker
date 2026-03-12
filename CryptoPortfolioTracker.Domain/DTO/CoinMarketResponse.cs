namespace CryptoPortfolioTracker.Domain.DTO;

public class CoinMarketResponse
{
    public CoinMarketResponseStatus Status { get; set; }
    public IEnumerable<CoinMarketCryptoAssetDto> Data { get; set; }
}