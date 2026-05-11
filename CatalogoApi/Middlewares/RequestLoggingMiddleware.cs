using System.Diagnostics;

namespace CatalogoApi.Middlewares
{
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
            var sw = Stopwatch.StartNew();
            var traceId = context.TraceIdentifier;
            var method = context.Request.Method;
            var path = context.Request.Path;

            _logger.LogInformation("[{TraceId}] {Method} {Path}", traceId, method, path);

            try
            {
                await _next(context);
            }
            finally
            {
                sw.Stop();
                var status = context.Response.StatusCode;
                var level = status >= 500 ? LogLevel.Error
                          : status >= 400 ? LogLevel.Warning
                          : LogLevel.Information;

                _logger.Log(level,
                                "[{TraceId}] {Method} {Path} | {StatusCode} | {ElapsedMs}ms",
                                traceId, method, path, status, sw.ElapsedMilliseconds);
            }
        }
    }
}
