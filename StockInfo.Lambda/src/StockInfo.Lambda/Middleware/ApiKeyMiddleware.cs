using System.Net;
using System.Text.Json;
using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.Middleware;

public sealed class ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
{
    private const string HeaderName = "X-Api-Key";
    private readonly string? _apiKey = configuration["Security:ApiKey"];

    public async Task InvokeAsync(HttpContext context)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var providedKey) || providedKey != _apiKey)
        {
            await WriteUnauthorizedAsync(context);
            return;
        }

        await next(context);
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context)
    {
        var response = new ApiResponse<object>(null, new ApiError("UNAUTHORIZED", "Invalid API key"), context.TraceIdentifier);
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        await JsonSerializer.SerializeAsync(context.Response.Body, response);
    }
}