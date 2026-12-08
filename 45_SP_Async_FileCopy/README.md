# Async Await: копіювання файлу (WinForms)

Запуск: `dotnet run --project FileCopier`

Шляхи можна ввести з клавіатури або обрати кнопками «From» / «To».
Копіювання — кнопкою «Copy» або клавішею Enter; виконується асинхронно (`ReadAsync`/`WriteAsync`)
з прогресом і можливістю скасування.
