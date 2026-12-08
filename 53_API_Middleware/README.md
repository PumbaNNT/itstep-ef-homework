# ASP.NET API — middleware та логування

Запуск: `dotnet run --project MiddlewareApi` → http://localhost:5080/swagger

Усі запити до API потребують заголовка `X-API-KEY: itstep-demo-key-2026` (кнопка Authorize у Swagger).

| № | Middleware |
|---|---|
| 1 | `RequestTimingMiddleware` — коли прийшов запит, коли пішла відповідь, тривалість у мс |
| 2 | `RequestInfoMiddleware` — метод, URL, статус-код, час виконання |
| 3 | `IpBlacklistMiddleware` — IP зі списку `Security:BlockedIps` отримують 403 |
| 4 | `RequestCounterMiddleware` — `Request #125: GET /api/products` |
| 5 | `ApiKeyMiddleware` — немає / неправильний `X-API-KEY` → 401 |
| 6 | Serilog — логи у консоль і файл `logs/log-<дата>.txt` |
