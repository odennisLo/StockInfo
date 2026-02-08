using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StockInfo.Lambda.Models;

namespace StockInfo.Lambda.Filters;

public sealed class ApiResponseFilter : IAsyncResultFilter
{
    public Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult objectResult)
        {
            if (IsApiResponse(objectResult.Value))
            {
                return next();
            }

            if (objectResult.Value is ApiError apiError)
            {
                var errorResponse = new ApiResponse<object>(null, apiError, context.HttpContext.TraceIdentifier);
                context.Result = new ObjectResult(errorResponse)
                {
                    StatusCode = objectResult.StatusCode
                };
                return next();
            }

            var response = new ApiResponse<object>(objectResult.Value, null, context.HttpContext.TraceIdentifier);
            context.Result = new ObjectResult(response)
            {
                StatusCode = objectResult.StatusCode
            };
            return next();
        }

        if (context.Result is StatusCodeResult statusCodeResult)
        {
            var error = statusCodeResult.StatusCode >= 400
                ? new ApiError("HTTP_ERROR", "Request failed")
                : null;
            var response = new ApiResponse<object>(null, error, context.HttpContext.TraceIdentifier);
            context.Result = new ObjectResult(response)
            {
                StatusCode = statusCodeResult.StatusCode
            };
        }

        return next();
    }

    private static bool IsApiResponse(object? value)
    {
        if (value is null)
        {
            return false;
        }

        var type = value.GetType();
        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ApiResponse<>);
    }
}