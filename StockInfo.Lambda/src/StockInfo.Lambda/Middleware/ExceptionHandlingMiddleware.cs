using System.Net;
using System.Text.Json;
using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError, "UNHANDLED", "Server error");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, string code, string message)
    {
        var response = new ApiResponse<object>(null, new ApiError(code, message), context.TraceIdentifier);
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await JsonSerializer.SerializeAsync(context.Response.Body, response);
    }
}