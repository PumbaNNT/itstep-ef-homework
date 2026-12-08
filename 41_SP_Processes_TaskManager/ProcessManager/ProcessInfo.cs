using System.Diagnostics;

namespace ProcessManager;

// Дані про процес для таблиці. Частина властивостей системних процесів
// недоступна без прав адміністратора — тоді показуємо "—".
public class ProcessInfo
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string StartTime { get; init; } = "—";
    public string Status { get; init; } = "";
    public string Priority { get; init; } = "—";
    public int Threads { get; init; }
    public string MemoryMb { get; init; } = "";

    public static ProcessInfo From(Process p)
    {
        return new ProcessInfo
        {
            Id = p.Id,
            Name = p.ProcessName,
            StartTime = Safe(() => p.StartTime.ToString("dd.MM.yyyy HH:mm:ss")),
            Status = Safe(() => p.Responding ? "Працює" : "Не відповідає"),
            Priority = Safe(() => p.PriorityClass.ToString()),
            Threads = SafeInt(() => p.Threads.Count),
            MemoryMb = Safe(() => (p.WorkingSet64 / 1024.0 / 1024.0).ToString("F1"))
        };
    }

    public static string Details(Process p)
    {
        var lines = new List<string>
        {
            $"Назва: {p.ProcessName}",
            $"PID: {p.Id}",
            $"Шлях: {Safe(() => p.MainModule?.FileName ?? "—")}",
            $"Заголовок вікна: {Safe(() => string.IsNullOrEmpty(p.MainWindowTitle) ? "—" : p.MainWindowTitle)}",
            $"Запущено: {Safe(() => p.StartTime.ToString("dd.MM.yyyy HH:mm:ss"))}",
            $"Час процесора: {Safe(() => p.TotalProcessorTime.ToString(@"hh\:mm\:ss"))}",
            $"Пріоритет: {Safe(() => p.PriorityClass.ToString())} (базовий {Safe(() => p.BasePriority.ToString())})",
            $"Потоків: {SafeInt(() => p.Threads.Count)}",
            $"Дескрипторів: {SafeInt(() => p.HandleCount)}",
            $"Пам'ять (Working Set): {Safe(() => (p.WorkingSet64 / 1024 / 1024) + " МБ")}",
            $"Пікова пам'ять: {Safe(() => (p.PeakWorkingSet64 / 1024 / 1024) + " МБ")}",
            $"Сесія: {SafeInt(() => p.SessionId)}"
        };
        return string.Join(Environment.NewLine, lines);
    }

    private static string Safe(Func<string> getter)
    {
        try { return getter(); }
        catch { return "—"; }
    }

    private static int SafeInt(Func<int> getter)
    {
        try { return getter(); }
        catch { return 0; }
    }
}
