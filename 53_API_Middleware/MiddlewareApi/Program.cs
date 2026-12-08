using MiddlewareApi.Middleware;
using MiddlewareApi.Services;
using Serilog;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 6. Логування у файл через сторонню бібліотеку Serilog (налаштування — appsettings.json, секція "Serilog")
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services));

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        // кнопка Authorize у Swagger для заголовка X-API-KEY
        options.AddSecurityDefinition("ApiKey", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = ApiKeyMiddleware.HeaderName,
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Description = "Значення з appsettings.json -> Security:ApiKey"
        });
        options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "ApiKey" }
                },
                Array.Empty<string>()
            }
        });
    });

    builder.Services.AddSingleton<IProductService, InMemoryProductService>();
    builder.Services.AddSingleton<RequestCounter>();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // Порядок важливий: спочатку блокування IP, потім лічильник і логування, потім перевірка ключа
    app.UseMiddleware<IpBlacklistMiddleware>();        // 3. заблоковані IP -> 403
    app.UseMiddleware<RequestCounterMiddleware>();     // 4. Request #125: GET /api/products
    app.UseMiddleware<RequestTimingMiddleware>();      // 1. коли прийшов запит / пішла відповідь / скільки мс
    app.UseMiddleware<RequestInfoMiddleware>();        // 2. метод, URL, статус-код, час виконання
    app.UseSerilogRequestLogging();                    // 6. стандартний лог запитів Serilog (у файл logs/)
    app.UseMiddleware<ApiKeyMiddleware>();             // 5. X-API-KEY -> 401 якщо немає / неправильний

    app.MapControllers();
    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Застосунок аварійно зупинився");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
