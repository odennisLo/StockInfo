using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using StockInfo.Lambda.DTOs;
using StockInfo.Lambda.Interfaces.Repositories;

namespace StockInfo.Lambda.Repositories;

public sealed class TwseStockRepository(HttpClient httpClient, IMemoryCache cache, ILogger<TwseStockRepository> logger)
    : IStockRepository
{
    private const string CacheKeyPrefix = "twse:stock:";

    public async Task<TwseApiResponse?> GetBySymbolAsync(string symbol, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(symbol))
        {
            return null;
        }

        var normalizedSymbol = symbol.Trim();
        var cacheKey = string.Concat(CacheKeyPrefix, normalizedSymbol);
        if (cache.TryGetValue(cacheKey, out TwseApiResponse? cached))
        {
            return cached;
        }

        try
        {
            var url = $"https://mis.twse.com.tw/stock/api/getStockInfo.jsp?ex_ch=tse_{normalizedSymbol}.tw";
            using var response = await httpClient.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("TWSE request failed for {Symbol}. Status {StatusCode}", normalizedSymbol, response.StatusCode);
                return null;
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var payload = await JsonSerializer.DeserializeAsync<TwseApiResponse>(stream, cancellationToken: cancellationToken);
            if (payload?.MsgArray is null || payload.MsgArray.Count == 0)
            {
                return null;
            }

            cache.Set(cacheKey, payload, TimeSpan.FromSeconds(5));
            return payload;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "TWSE request failed for {Symbol}", normalizedSymbol);
            return null;
        }
    }
}