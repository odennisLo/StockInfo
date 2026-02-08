namespace StockInfo.Lambda.DTOs;

public sealed class RealtimeQuoteDto
{
    public RealtimeQuoteDto(decimal? lastPrice, decimal? openPrice, decimal? highPrice, decimal? lowPrice, long? volume)
    {
        LastPrice = lastPrice;
        OpenPrice = openPrice;
        HighPrice = highPrice;
        LowPrice = lowPrice;
        Volume = volume;
    }

    public decimal? LastPrice { get; }
    public decimal? OpenPrice { get; }
    public decimal? HighPrice { get; }
    public decimal? LowPrice { get; }
    public long? Volume { get; }
}