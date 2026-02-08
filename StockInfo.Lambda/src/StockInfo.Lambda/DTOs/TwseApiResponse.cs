using System.Text.Json.Serialization;

namespace StockInfo.Lambda.DTOs;

public sealed class TwseApiResponse
{
    [JsonPropertyName("msgArray")]
    public IReadOnlyCollection<TwseStockInfoDto>? MsgArray { get; set; }

    [JsonPropertyName("referer")]
    public string? Referer { get; set; }

    [JsonPropertyName("userDelay")]
    public int? UserDelay { get; set; }

    [JsonPropertyName("rtcode")]
    public string? RtCode { get; set; }

    [JsonPropertyName("queryTime")]
    public TwseQueryTimeDto? QueryTime { get; set; }

    [JsonPropertyName("rtmessage")]
    public string? RtMessage { get; set; }

    [JsonPropertyName("exKey")]
    public string? ExKey { get; set; }

    [JsonPropertyName("cachedAlive")]
    public int? CachedAlive { get; set; }
}