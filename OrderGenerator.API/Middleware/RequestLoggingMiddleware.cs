using System.Diagnostics;

namespace OrderGenerator.API.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = Guid.NewGuid().ToString("N")[..8];
        context.Items["RequestId"] = requestId;

        var stopwatch = Stopwatch.StartNew();
        var originalBodyStream = context.Response.Body;

        try
        {
            using (var memoryStream = new MemoryStream())
            {
                context.Response.Body = memoryStream;

                _logger.LogInformation(
                    "Request started - RequestId: {RequestId}, Method: {Method}, Path: {Path}",
                    requestId, context.Request.Method, context.Request.Path);

                await _next(context);

                stopwatch.Stop();

                memoryStream.Position = 0;
                await memoryStream.CopyToAsync(originalBodyStream);

                _logger.LogInformation(
                    "Request completed - RequestId: {RequestId}, StatusCode: {StatusCode}, Duration: {Duration}ms",
                    requestId, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
            }
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            context.Response.Body = originalBodyStream;

            _logger.LogError(ex,
                "Request failed - RequestId: {RequestId}, Method: {Method}, Path: {Path}, Duration: {Duration}ms",
                requestId, context.Request.Method, context.Request.Path, stopwatch.ElapsedMilliseconds);

            throw;
        }
    }
}

public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestLoggingMiddleware>();
    }
}
