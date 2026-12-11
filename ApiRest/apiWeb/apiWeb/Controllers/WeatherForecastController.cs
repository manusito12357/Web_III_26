using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace apiWeb.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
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
