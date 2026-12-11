using System.Diagnostics;

namespace apiWeb.Middlewares
{
    public class AuditoriaMiddleware : IMiddleware
    {
        private readonly ILogger<AuditoriaMiddleware> _logger;

        public AuditoriaMiddleware(ILogger<AuditoriaMiddleware> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation("--> {Method} {Path}", context.Request.Method, context.Request.Path);

            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Append("X-Procesado-Por", "AuditoriaMiddleware-ASPNET");
                return Task.CompletedTask;
            });

            await next(context);

            stopwatch.Stop();
            _logger.LogInformation("<-- {StatusCode} en {Elapsed}ms", context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}
