using Microsoft.AspNetCore.Mvc;
using StockInfo.Lambda.DTOs;
using StockInfo.Lambda.Interfaces.Services;
using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.Controllers;

[ApiController]
[Route("api/v1/orders")]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderResponseDto>> CreateOrder(
        [FromBody] OrderCreateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await orderService.CreateAsync(request, cancellationToken);
        if (result is null)
        {
            return NotFound(new ApiError("NOT_FOUND", "Stock not found"));
        }

        return CreatedAtAction(nameof(GetOrderById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderResponseDto>> GetOrderById(Guid id, CancellationToken cancellationToken)
    {
        var result = await orderService.GetByIdAsync(id, cancellationToken);
        if (result is null)
        {
            return NotFound(new ApiError("NOT_FOUND", "Order not found"));
        }

        return Ok(result);
    }
}