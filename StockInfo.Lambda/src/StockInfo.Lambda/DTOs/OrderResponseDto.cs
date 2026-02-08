using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.DTOs;

public sealed class OrderResponseDto
{
    public OrderResponseDto(Guid id, string symbol, OrderSide side, decimal price, int quantity, OrderStatus status, DateTimeOffset createdAt)
    {
        Id = id;
        Symbol = symbol;
        Side = side;
        Price = price;
        Quantity = quantity;
        Status = status;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }
    public string Symbol { get; }
    public OrderSide Side { get; }
    public decimal Price { get; }
    public int Quantity { get; }
    public OrderStatus Status { get; }
    public DateTimeOffset CreatedAt { get; }
}