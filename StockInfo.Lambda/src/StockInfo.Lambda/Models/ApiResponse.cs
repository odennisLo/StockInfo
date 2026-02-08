namespace StockInfo.Lambda.Models;

public sealed class ApiResponse<T>
{
    public ApiResponse(T? data, ApiError? error, string traceId)
    {
        Data = data;
        Error = error;
        TraceId = traceId;
        Success = error is null;
    }

    public bool Success { get; }
    public T? Data { get; }
    public ApiError? Error { get; }
    public string TraceId { get; }
}