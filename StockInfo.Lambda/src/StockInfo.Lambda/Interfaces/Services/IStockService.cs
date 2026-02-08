using StockInfo.Lambda.DTOs;
using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.Interfaces.Services;

public interface IStockService
{
    Task<PagedResult<TwseStockInfoDto>> GetStocksAsync(string? symbol, string? keyword, int page, int pageSize, CancellationToken cancellationToken);
    Task<TwseApiResponse?> GetStockAsync(string symbol, CancellationToken cancellationToken);
}