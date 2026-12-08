using System.Diagnostics;

namespace MiddlewareApi.Middleware;

// 1. Логує, коли прийшов запит, коли відправилася відповідь і скільки це зайняло (мс)
public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        DateTime startedAt = DateTime.Now;
        var stopwatch = Stopwatch.StartNew();
        logger.LogInformation("Запит прийшов о {StartedAt:HH:mm:ss.fff}: {Path}", startedAt, context.Request.Path);

        try
        {
            await next(context);
        }
        finally
        {
            stopwatch.Stop();
            logger.LogInformation("Відповідь відправлена о {FinishedAt:HH:mm:ss.fff}, обробка тривала {Elapsed} мс",
                DateTime.Now, stopwatch.ElapsedMilliseconds);
        }
    }
}
