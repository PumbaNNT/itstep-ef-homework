using System.Security.Cryptography;
using System.Text;

namespace MiddlewareApi.Middleware;

// 5. Перевіряє заголовок X-API-KEY. Немає або неправильний -> 401 Unauthorized, інакше — далі.
// Swagger (/swagger) пропускаємо без ключа, щоб можна було відкрити документацію.
public class ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyMiddleware> logger)
{
    public const string HeaderName = "X-API-KEY";
    private readonly string _apiKey = configuration["Security:ApiKey"]
        ?? throw new InvalidOperationException("Не задано Security:ApiKey в appsettings.json");

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var provided) || !IsValid(provided.ToString()))
        {
            logger.LogWarning("Невірний або відсутній {Header} для {Path}", HeaderName, context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = $"Потрібен правильний заголовок {HeaderName}" });
            return;
        }

        await next(context);
    }

    // порівняння за сталий час, щоб не можна було підбирати ключ за часом відповіді
    private bool IsValid(string provided) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(provided), Encoding.UTF8.GetBytes(_apiKey));
}
