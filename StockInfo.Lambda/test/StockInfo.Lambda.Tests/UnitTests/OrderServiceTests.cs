using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NUnit.Framework;
using StockInfo.Lambda.DTOs;
using StockInfo.Lambda.Interfaces.Repositories;
using StockInfo.Lambda.Models;
using StockInfo.Lambda.Repositories;
using StockInfo.Lambda.Services;

namespace StockInfo.Lambda.Tests.UnitTests;

[TestFixture]
public sealed class OrderServiceTests
{
    [Test]
    public async Task CreateAsync_ReturnsOrder_WhenStockExists()
    {
        var orderRepository = new InMemoryOrderRepository();
        var stockRepository = Substitute.For<IStockRepository>();
        stockRepository.GetBySymbolAsync("2330", Arg.Any<CancellationToken>()).Returns(new TwseApiResponse
        {
            MsgArray = [new TwseStockInfoDto { Symbol = "2330", Name = "台積電" }]
        });

        var service = new OrderService(orderRepository, stockRepository, NullLogger<OrderService>.Instance);

        var request = new OrderCreateRequest
        {
            Symbol = "2330",
            Side = OrderSide.Buy,
            Price = 600,
            Quantity = 1
        };

        var result = await service.CreateAsync(request, CancellationToken.None);

        Assert.That(result, Is.Not.Null);
        Assert.That(result?.Symbol, Is.EqualTo("2330"));
    }

    [Test]
    public async Task CreateAsync_ReturnsNull_WhenStockNotFound()
    {
        var orderRepository = new InMemoryOrderRepository();
        var stockRepository = Substitute.For<IStockRepository>();
        stockRepository.GetBySymbolAsync("9999", Arg.Any<CancellationToken>()).Returns((TwseApiResponse?)null);

        var service = new OrderService(orderRepository, stockRepository, NullLogger<OrderService>.Instance);

        var request = new OrderCreateRequest
        {
            Symbol = "9999",
            Side = OrderSide.Buy,
            Price = 600,
            Quantity = 1
        };

        var result = await service.CreateAsync(request, CancellationToken.None);

        Assert.That(result, Is.Null);
    }
}