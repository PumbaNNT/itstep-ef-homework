using System.Diagnostics;

namespace MiddlewareApi.Middleware;

// 2. Виводить у консоль HTTP-метод, URL, статус-код відповіді та час виконання запиту
public class RequestInfoMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        await next(context);
        stopwatch.Stop();

        var request = context.Request;
        string url = $"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}";
        Console.WriteLine($"[INFO] {request.Method} {url} -> {context.Response.StatusCode} ({stopwatch.Elapsed.TotalMilliseconds:F1} мс)");
    }
}
