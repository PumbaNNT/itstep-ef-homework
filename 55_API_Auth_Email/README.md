# ASP.NET API — зміна / скидання пароля, зміна email

Продовження проєкту з JWT і ролями. Запуск: `dotnet run --project AuthApi` → http://localhost:5091/swagger

1. `POST /api/account/change-password` — зміна пароля (потрібен поточний).
2. `POST /api/account/forgot-password` — генерується одноразовий токен (у БД лише його SHA-256 хеш, діє 1 год)
   і надсилається лист з кнопкою → сторінка `/account/reset-password?token=...` з формою нового пароля
   → `POST /api/account/reset-password`.
3. `POST /api/account/change-email` — лист з підтвердженням надсилається на нову пошту; email змінюється
   тільки після переходу за посиланням `GET /api/account/confirm-email-change?token=...`.

Пошта (`appsettings.json` → `Email`): за замовчуванням `Mode: Pickup` — листи зберігаються як `.eml` у папці `emails`
(відкриваються в Outlook / поштовому клієнті). Для реальної відправки: `Mode: Smtp`, Host/Port/UserName/Password.
