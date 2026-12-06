using System.Diagnostics;
using MarketPulse.API.Models;
using MarketPulse.Application.Exceptions;

namespace MarketPulse.API.Middleware;

public sealed class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
public async Task InvokeAsync(HttpContext context)
{
    try
    {
        await _next(context);
    }
    catch (OperationCanceledException)
        when (context.RequestAborted.IsCancellationRequested)
    {
        _logger.LogDebug(
            "Request was cancelled by the client. Method: {Method}, Path: {Path}",
            context.Request.Method,
            context.Request.Path);
    }
    catch (Exception exception)
    {
        var traceId = Activity.Current?.TraceId.ToString()
                      ?? context.TraceIdentifier;

        var (statusCode, message) = exception switch
        {
            DuplicateInstrumentException =>
                (StatusCodes.Status409Conflict, exception.Message),

            KeyNotFoundException =>
                (StatusCodes.Status404NotFound, exception.Message),

            ArgumentException =>
                (StatusCodes.Status400BadRequest, exception.Message),

            _ =>
                (StatusCodes.Status500InternalServerError,
                 "An unexpected error occurred.")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}, Method: {Method}, Path: {Path}",
                traceId,
                context.Request.Method,
                context.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                "Request failed. StatusCode: {StatusCode}, Message: {Message}, TraceId: {TraceId}",
                statusCode,
                message,
                traceId);
        }

        if (context.Response.HasStarted)
        {
            throw;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        var response = new ApiErrorResponse(
            statusCode,
            message,
            traceId);

        await context.Response.WriteAsJsonAsync(response);
    }
}
}