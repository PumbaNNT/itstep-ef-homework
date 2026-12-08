# Синхронізація потоків: Interlocked, Monitor

Запуск: `dotnet run --project TextAnalyzer -- samples` (або без аргумента — програма запитає директорію).

Кожен `.txt` файл аналізується в окремому потоці (слова, рядки, розділові знаки).
Загальний результат — клас `AnalysisResult`: `Words` і `Lines` оновлюються через `Interlocked`,
`Punctuation` — під `Monitor.Enter/Exit`.
