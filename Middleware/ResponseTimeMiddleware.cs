using System.Diagnostics;

namespace dz24.Middleware
{
    public class ResponseTimeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ResponseTimeMiddleware> _logger;
        private const long WarningThresholdMs = 500;

        public ResponseTimeMiddleware(RequestDelegate next, ILogger<ResponseTimeMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            await _next(context);

            stopwatch.Stop();
            var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;

            _logger.LogInformation($"Request processed in {elapsedMilliseconds} ms");

            if (elapsedMilliseconds > WarningThresholdMs)
            {
                _logger.LogWarning($"Request took too long: {elapsedMilliseconds} ms (threshold: {WarningThresholdMs} ms)");
            }
        }
    }
}