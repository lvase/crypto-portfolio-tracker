using System.Text.Json.Serialization;

namespace CryptoPortfolioTracker.Domain.DTO;

public class CoinMarketResponseStatus
{
    [JsonPropertyName("error_message")]
    public string ErrorMessage { get; set; }
    [JsonPropertyName("total_count")]
    public int TotalCount { get; set; }
}