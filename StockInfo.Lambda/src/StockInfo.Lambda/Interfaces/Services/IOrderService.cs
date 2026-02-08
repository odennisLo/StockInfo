using StockInfo.Lambda.DTOs;

namespace StockInfo.Lambda.Interfaces.Services;

public interface IOrderService
{
    Task<OrderResponseDto?> CreateAsync(OrderCreateRequest request, CancellationToken cancellationToken);
    Task<OrderResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}