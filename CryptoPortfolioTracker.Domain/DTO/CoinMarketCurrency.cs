using System.Text.Json.Serialization;

namespace CryptoPortfolioTracker.Domain.DTO;

public class CoinMarketCurrency
{
    public double Price { get; set; }
    [JsonPropertyName("volume_24h")]
    public double Volume { get; set; }
    [JsonPropertyName("percent_change_24h")]
    public double PercentChange { get; set; }
    [JsonPropertyName("percent_change_1h")]
    public double PercentChangeLastHour { get; set; }
    [JsonPropertyName("percent_change_7d")]
    public double PercentChangeLastWeek { get; set; }
    [JsonPropertyName("percent_change_30d")]
    public double PercentChangeLastMonth { get; set; }
    [JsonPropertyName("percent_change_60d")]
    public double PercentChangeLastTwoMonths { get; set; }
    [JsonPropertyName("percent_change_90d")]
    public double PercentChangeLastThreeMonths { get; set; }
}