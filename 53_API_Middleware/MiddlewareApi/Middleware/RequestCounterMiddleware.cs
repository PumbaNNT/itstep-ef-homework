namespace MiddlewareApi.Middleware;

// Лічильник реєструється як Singleton — одне значення на весь сервер
public class RequestCounter
{
    private long _count;
    public long Next() => Interlocked.Increment(ref _count);
    public long Total => Interlocked.Read(ref _count);
}

// 4. Рахує загальну кількість запитів і виводить: Request #125: GET /api/products
public class RequestCounterMiddleware(RequestDelegate next, RequestCounter counter)
{
    public async Task InvokeAsync(HttpContext context)
    {
        long number = counter.Next();
        Console.WriteLine($"Request #{number}: {context.Request.Method} {context.Request.Path}{context.Request.QueryString}");
        context.Response.Headers["X-Request-Number"] = number.ToString();
        await next(context);
    }
}
