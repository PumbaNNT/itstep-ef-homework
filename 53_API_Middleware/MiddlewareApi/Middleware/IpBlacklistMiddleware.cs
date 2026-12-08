using System.Net;

namespace MiddlewareApi.Middleware;

// 3. Список заблокованих IP (appsettings.json -> Security:BlockedIps). Запит з такого IP -> 403 Forbidden
public class IpBlacklistMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<IpBlacklistMiddleware> _logger;
    private readonly HashSet<IPAddress> _blocked;

    public IpBlacklistMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<IpBlacklistMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _blocked = configuration.GetSection("Security:BlockedIps").Get<string[]>()?
            .Select(ip => IPAddress.TryParse(ip, out var address) ? Normalize(address) : null)
            .OfType<IPAddress>()
            .ToHashSet() ?? new HashSet<IPAddress>();
    }

    public async Task InvokeAsync(HttpContext context)
    {
        IPAddress? remote = context.Connection.RemoteIpAddress;
        if (remote != null && _blocked.Contains(Normalize(remote)))
        {
            _logger.LogWarning("Заблоковано запит з IP {Ip}", remote);
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { error = "Доступ з вашої IP-адреси заборонено" });
            return;
        }
        await _next(context);
    }

    // ::ffff:127.0.0.1 -> 127.0.0.1
    private static IPAddress Normalize(IPAddress address) => address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
}
