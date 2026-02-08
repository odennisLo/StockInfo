using System.Text.Json.Serialization;

namespace StockInfo.Lambda.DTOs;

public sealed class TwseStockInfoDto
{
    [JsonPropertyName("@")]
    public string? SymbolTag { get; set; }

    [JsonPropertyName("tv")]
    public string? TradeVolume { get; set; }

    [JsonPropertyName("ps")]
    public string? PreviousSession { get; set; }

    [JsonPropertyName("pid")]
    public string? PriceId { get; set; }

    [JsonPropertyName("pz")]
    public string? PrevClosePrice { get; set; }

    [JsonPropertyName("bp")]
    public string? BestBidPrice { get; set; }

    [JsonPropertyName("fv")]
    public string? FloatingVolume { get; set; }

    [JsonPropertyName("oa")]
    public string? OpenAskPrice { get; set; }

    [JsonPropertyName("ob")]
    public string? OpenBidPrice { get; set; }

    [JsonPropertyName("m%")]
    public string? MarginPercent { get; set; }

    [JsonPropertyName("^")]
    public string? TradeDateShort { get; set; }

    [JsonPropertyName("key")]
    public string? CacheKey { get; set; }

    [JsonPropertyName("a")]
    public string? AskPrices { get; set; }

    [JsonPropertyName("b")]
    public string? BidPrices { get; set; }

    [JsonPropertyName("c")]
    public string? Symbol { get; set; }

    [JsonPropertyName("#")]
    public string? ReferenceId { get; set; }

    [JsonPropertyName("d")]
    public string? TradeDate { get; set; }

    [JsonPropertyName("%")]
    public string? TradeTime { get; set; }

    [JsonPropertyName("ch")]
    public string? SymbolWithMarket { get; set; }

    [JsonPropertyName("tlong")]
    public string? TradeTimestamp { get; set; }

    [JsonPropertyName("ot")]
    public string? OpenTime { get; set; }

    [JsonPropertyName("f")]
    public string? AskVolumes { get; set; }

    [JsonPropertyName("g")]
    public string? BidVolumes { get; set; }

    [JsonPropertyName("ip")]
    public string? IndustryPrice { get; set; }

    [JsonPropertyName("mt")]
    public string? MatchTime { get; set; }

    [JsonPropertyName("ov")]
    public string? OpeningVolume { get; set; }

    [JsonPropertyName("h")]
    public string? HighPrice { get; set; }

    [JsonPropertyName("i")]
    public string? IndustryId { get; set; }

    [JsonPropertyName("it")]
    public string? IndustryType { get; set; }

    [JsonPropertyName("oz")]
    public string? OpeningPrice { get; set; }

    [JsonPropertyName("l")]
    public string? LowPrice { get; set; }

    [JsonPropertyName("n")]
    public string? Name { get; set; }

    [JsonPropertyName("o")]
    public string? OpenPrice { get; set; }

    [JsonPropertyName("p")]
    public string? ReferencePrice { get; set; }

    [JsonPropertyName("ex")]
    public string? Market { get; set; }

    [JsonPropertyName("s")]
    public string? TradeQuantity { get; set; }

    [JsonPropertyName("t")]
    public string? QuoteTime { get; set; }

    [JsonPropertyName("u")]
    public string? UpperLimit { get; set; }

    [JsonPropertyName("v")]
    public string? TotalVolume { get; set; }

    [JsonPropertyName("w")]
    public string? LowerLimit { get; set; }

    [JsonPropertyName("nf")]
    public string? FullName { get; set; }

    [JsonPropertyName("y")]
    public string? ReferencePriceYesterday { get; set; }

    [JsonPropertyName("z")]
    public string? LastPrice { get; set; }

    [JsonPropertyName("ts")]
    public string? TradeStatus { get; set; }
}