using Microsoft.AspNetCore.Mvc;
using StockInfo.Lambda.DTOs;
using StockInfo.Lambda.Interfaces.Services;
using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.Controllers;

[ApiController]
[Route("api/v1/stocks")]
public sealed class StocksController(IStockService stockService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<TwseStockInfoDto>>> GetStocks(
        [FromQuery] string? symbol,
        [FromQuery] string? keyword,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (page <= 0 || pageSize <= 0 || pageSize > 100)
        {
            return BadRequest(new ApiError("INVALID_PAGING", "Page or pageSize is invalid"));
        }

        var result = await stockService.GetStocksAsync(symbol, keyword, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{symbol}")]
    public async Task<ActionResult<TwseApiResponse>> GetStock(string symbol, CancellationToken cancellationToken)
    {
        var result = await stockService.GetStockAsync(symbol, cancellationToken);
        if (result is null)
        {
            return NotFound(new ApiError("NOT_FOUND", "Stock not found"));
        }

        return Ok(result);
    }
}