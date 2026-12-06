namespace MarketPulse.API.Models;

public sealed record ApiErrorResponse(
    int StatusCode,
    string Message,
    string TraceId,
    IDictionary<string, string[]>? Errors = null
);