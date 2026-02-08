namespace StockInfo.Lambda.DTOs;

public sealed class StockListItemDto
{
    public StockListItemDto(string symbol, string name, string market, string industry)
    {
        Symbol = symbol;
        Name = name;
        Market = market;
        Industry = industry;
    }

    public string Symbol { get; }
    public string Name { get; }
    public string Market { get; }
    public string Industry { get; }
}