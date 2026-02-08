using StockInfo.Lambda.DTOs;
using StockInfo.Lambda.Interfaces.Repositories;
using StockInfo.Lambda.Interfaces.Services;
using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.Services;

public sealed class OrderService(
    IOrderRepository orderRepository,
    IStockRepository stockRepository,
    ILogger<OrderService> logger)
    : IOrderService
{
    public async Task<OrderResponseDto?> CreateAsync(OrderCreateRequest request, CancellationToken cancellationToken)
    {
        var response = await stockRepository.GetBySymbolAsync(request.Symbol, cancellationToken);
        var stock = response?.MsgArray?.FirstOrDefault();
        if (stock is null)
        {
            return null;
        }

        var orderSymbol = string.IsNullOrWhiteSpace(stock.Symbol) ? request.Symbol.Trim() : stock.Symbol;
        var order = new Order(
            Guid.NewGuid(),
            orderSymbol,
            request.Side,
            request.Price,
            request.Quantity,
            OrderStatus.Accepted,
            DateTimeOffset.UtcNow);

        var saved = await orderRepository.AddAsync(order, cancellationToken);
        logger.LogInformation("Order created {OrderId} for {Symbol}", saved.Id, saved.Symbol);

        return new OrderResponseDto(saved.Id, saved.Symbol, saved.Side, saved.Price, saved.Quantity, saved.Status, saved.CreatedAt);
    }

    public async Task<OrderResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return null;
        }

        return new OrderResponseDto(order.Id, order.Symbol, order.Side, order.Price, order.Quantity, order.Status, order.CreatedAt);
    }
}