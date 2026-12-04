using System.Diagnostics;
using System.Text.Json;

namespace UserManagementApi.Middleware;

public class RequestLoggingAndExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingAndExceptionMiddleware> _logger;

    public RequestLoggingAndExceptionMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingAndExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;

        try
        {
            await _next(context);
            stopwatch.Stop();

            _logger.LogInformation(
                "HTTP {Method} {Path} -> {StatusCode} ({ElapsedMs} ms)",
                method,
                path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds
            );
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(
                ex,
                "Unhandled error on HTTP {Method} {Path} after {ElapsedMs} ms",
                method,
                path,
                stopwatch.ElapsedMilliseconds
            );

            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                var payload = JsonSerializer.Serialize(new
                {
                    message = "An unexpected error occurred while processing the request."
                });

                await context.Response.WriteAsync(payload);
            }
        }
    }
}