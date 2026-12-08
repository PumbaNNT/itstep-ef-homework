# ASP.NET API — Quartz: привітання з днем народження

Продовження попереднього проєкту. Запуск: `dotnet run --project AuthApi` → http://localhost:5092/swagger

- У `User` додано `BirthDate` і `IsSubscribed` (можна передати при реєстрації або змінити:
  `PUT /api/profile/birth-date`, `POST /api/profile/subscribe`, `POST /api/profile/unsubscribe`).
- `BirthdayGreetingJob` (Quartz) щодня о 09:00 (`Quartz:BirthdayCron`) знаходить підписаних користувачів,
  у яких сьогодні день народження, і надсилає їм лист-привітання. Повторно в той самий рік не вітає;
  народжених 29 лютого у невисокосний рік вітає 28 лютого.
- Для перевірки адмін може запустити задачу вручну: `POST /api/admin/jobs/birthday-greetings/run`.
