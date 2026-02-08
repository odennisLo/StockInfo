using System.ComponentModel.DataAnnotations;
using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.DTOs;

public sealed class OrderCreateRequest
{
    [Required]
    [StringLength(10, MinimumLength = 2)]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    public OrderSide Side { get; set; }

    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }

    [Range(1, 1_000_000)]
    public int Quantity { get; set; }
}