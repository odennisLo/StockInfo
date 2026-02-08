using StockInfo.Lambda.DTOs;

namespace StockInfo.Lambda.Interfaces.Repositories;

public interface IStockRepository
{
    Task<TwseApiResponse?> GetBySymbolAsync(string symbol, CancellationToken cancellationToken);
}