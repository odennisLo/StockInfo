using System.Text.Json.Serialization;

namespace StockInfo.Lambda.DTOs;

public sealed class TwseQueryTimeDto
{
    [JsonPropertyName("sysDate")]
    public string? SystemDate { get; set; }

    [JsonPropertyName("stockInfoItem")]
    public int? StockInfoItem { get; set; }

    [JsonPropertyName("stockInfo")]
    public int? StockInfo { get; set; }

    [JsonPropertyName("sessionStr")]
    public string? SessionStr { get; set; }

    [JsonPropertyName("sysTime")]
    public string? SystemTime { get; set; }

    [JsonPropertyName("showChart")]
    public bool? ShowChart { get; set; }

    [JsonPropertyName("sessionFromTime")]
    public int? SessionFromTime { get; set; }

    [JsonPropertyName("sessionLatestTime")]
    public int? SessionLatestTime { get; set; }
}