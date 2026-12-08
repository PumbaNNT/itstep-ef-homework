# ASP.NET API — JWT та ролі

Запуск: `dotnet run --project AuthApi` → http://localhost:5090/swagger (база SQLite `auth.db` створюється автоматично).

Адмін: `admin@api.local` / `Admin123!`

1. `RoleRepository` + `RoleService` (CRUD, ім'я ролі унікальне без урахування регістру; також унікальний індекс у БД).
2. При логіні ролі користувача додаються в JWT (`/api/auth/me` показує ролі з токена).
3. `POST /api/auth/register` — реєстрація, у відповіді одразу JWT.

Керування ролями та призначення ролей користувачам — лише для ролі Admin.
