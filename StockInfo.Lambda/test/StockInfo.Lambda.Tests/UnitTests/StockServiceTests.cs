using Microsoft.Extensions.Caching.Memory;
using NSubstitute;
using NUnit.Framework;
using StockInfo.Lambda.DTOs;
using StockInfo.Lambda.Interfaces.Repositories;
using StockInfo.Lambda.Services;

namespace StockInfo.Lambda.Tests.UnitTests;

[TestFixture]
public sealed class StockServiceTests
{
    [Test]
    public async Task GetStocksAsync_ReturnsPagedData()
    {
        var repository = Substitute.For<IStockRepository>();
        repository.GetBySymbolAsync("2330", Arg.Any<CancellationToken>()).Returns(new TwseApiResponse
        {
            MsgArray = [new TwseStockInfoDto { Symbol = "2330", Name = "台積電" }]
        });

        var cache = new MemoryCache(new MemoryCacheOptions());
        var service = new StockService(repository, cache);

        var result = await service.GetStocksAsync("2330", null, 1, 10, CancellationToken.None);

        Assert.That(result.Items.Count, Is.EqualTo(1));
        Assert.That(result.TotalCount, Is.EqualTo(1));
    }

    [Test]
    public async Task GetStockAsync_ReturnsNull_WhenNotFound()
    {
        var repository = Substitute.For<IStockRepository>();
        repository.GetBySymbolAsync("9999", Arg.Any<CancellationToken>()).Returns((TwseApiResponse?)null);

        var cache = new MemoryCache(new MemoryCacheOptions());
        var service = new StockService(repository, cache);

        var result = await service.GetStockAsync("9999", CancellationToken.None);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetStocksAsync_KeywordOnly_UsesCacheFullName()
    {
        var repository = Substitute.For<IStockRepository>();
        repository.GetBySymbolAsync("2330", Arg.Any<CancellationToken>()).Returns(new TwseApiResponse
        {
            MsgArray =
            [
                new TwseStockInfoDto
                {
                    Symbol = "2330",
                    Name = "台積電",
                    FullName = "台灣積體電路製造股份有限公司"
                }
            ]
        });

        var cache = new MemoryCache(new MemoryCacheOptions());
        var service = new StockService(repository, cache);

        await service.GetStocksAsync("2330", null, 1, 10, CancellationToken.None);
        var result = await service.GetStocksAsync(null, "積體", 1, 10, CancellationToken.None);

        Assert.That(result.Items.Count, Is.EqualTo(1));
        Assert.That(result.TotalCount, Is.EqualTo(1));
    }
}