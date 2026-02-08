using StockInfo.Lambda.DTOs;
using StockInfo.Lambda.Interfaces.Repositories;
using StockInfo.Lambda.Interfaces.Services;
using StockInfo.Lambda.Models;
using Microsoft.Extensions.Caching.Memory;

namespace StockInfo.Lambda.Services;

public sealed class StockService(IStockRepository stockRepository, IMemoryCache cache) : IStockService
{
    private const string StockCacheKey = "stocks:cache";

    public async Task<PagedResult<TwseStockInfoDto>> GetStocksAsync(string? symbol, string? keyword, int page, int pageSize, CancellationToken cancellationToken)
    {
        var querySymbol = !string.IsNullOrWhiteSpace(symbol)
            ? symbol.Trim()
            : (string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim());

        if (string.IsNullOrWhiteSpace(symbol) && string.IsNullOrWhiteSpace(keyword))
        {
            var cachedAll = GetCachedStocks();
            return ToPagedResult(cachedAll, page, pageSize);
        }

        if (string.IsNullOrWhiteSpace(symbol) && !string.IsNullOrWhiteSpace(keyword))
        {
            var cached = GetCachedStocks();
            var filtered = cached
                .Where(item => !string.IsNullOrWhiteSpace(item.FullName)
                    && item.FullName.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToArray();

            return ToPagedResult(filtered, page, pageSize);
        }

        if (string.IsNullOrWhiteSpace(querySymbol))
        {
            return new PagedResult<TwseStockInfoDto>(Array.Empty<TwseStockInfoDto>(), page, pageSize, 0);
        }

        var response = await stockRepository.GetBySymbolAsync(querySymbol, cancellationToken);
        var stock = response?.MsgArray?.FirstOrDefault();
        if (stock is null)
        {
            return new PagedResult<TwseStockInfoDto>(Array.Empty<TwseStockInfoDto>(), page, pageSize, 0);
        }

        AddOrUpdateCache(stock);

        if (!string.IsNullOrWhiteSpace(keyword)
            && !string.IsNullOrWhiteSpace(stock.Name)
            && !stock.Name.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase)
            && !string.Equals(stock.Symbol ?? string.Empty, keyword.Trim(), StringComparison.OrdinalIgnoreCase)
            && (string.IsNullOrWhiteSpace(stock.FullName)
                || !stock.FullName.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return new PagedResult<TwseStockInfoDto>(Array.Empty<TwseStockInfoDto>(), page, pageSize, 0);
        }

        var allItems = new[] { stock };
        return ToPagedResult(allItems, page, pageSize);
    }

    public Task<TwseApiResponse?> GetStockAsync(string symbol, CancellationToken cancellationToken)
    {
        return stockRepository.GetBySymbolAsync(symbol, cancellationToken);
    }

    private IReadOnlyCollection<TwseStockInfoDto> GetCachedStocks()
    {
        if (cache.TryGetValue(StockCacheKey, out IReadOnlyCollection<TwseStockInfoDto>? cached) && cached is not null)
        {
            return cached;
        }

        return Array.Empty<TwseStockInfoDto>();
    }

    private void AddOrUpdateCache(TwseStockInfoDto stock)
    {
        var current = GetCachedStocks().ToList();
        var index = current.FindIndex(item => string.Equals(item.Symbol, stock.Symbol, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            current[index] = stock;
        }
        else
        {
            current.Add(stock);
        }

        cache.Set(StockCacheKey, current, TimeSpan.FromMinutes(5));
    }

    private static PagedResult<TwseStockInfoDto> ToPagedResult(IReadOnlyCollection<TwseStockInfoDto> items, int page, int pageSize)
    {
        var totalCount = items.Count;
        var pagedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArray();

        return new PagedResult<TwseStockInfoDto>(pagedItems, page, pageSize, totalCount);
    }
}