namespace StockInfo.Lambda.DTOs;

public sealed class StockDetailDto
{
    public StockDetailDto(string symbol, string name, string market, string industry, RealtimeQuoteDto? realtimeQuote)
    {
        Symbol = symbol;
        Name = name;
        Market = market;
        Industry = industry;
        RealtimeQuote = realtimeQuote;
    }

    public string Symbol { get; }
    public string Name { get; }
    public string Market { get; }
    public string Industry { get; }
    public RealtimeQuoteDto? RealtimeQuote { get; }
}