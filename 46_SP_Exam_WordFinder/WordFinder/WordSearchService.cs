using System.Text;
using System.Text.RegularExpressions;

namespace WordFinder;

public record SearchResult(string FileName, string FilePath, int Count);

public record SearchProgress(int Processed, int Total, string CurrentFile);

public static class WordSearchService
{
    private static readonly HashSet<string> TextExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".txt", ".cs", ".md", ".json", ".xml", ".html", ".htm", ".css", ".js", ".csv", ".log", ".ini", ".config", ".sql", ".py"
    };

    // Асинхронний пошук слова у всіх файлах директорії (включно з піддиректоріями)
    public static async Task<List<SearchResult>> SearchAsync(string directory, string word,
        IProgress<SearchProgress>? progress = null, CancellationToken token = default)
    {
        // збір списку файлів теж виконуємо у фоні — директорія може бути великою
        List<string> files = await Task.Run(() => EnumerateFilesSafe(directory)
            .Where(f => TextExtensions.Contains(Path.GetExtension(f)))
            .ToList(), token);

        var pattern = new Regex($@"(?<![\p{{L}}\p{{N}}_]){Regex.Escape(word)}(?![\p{{L}}\p{{N}}_])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        var results = new List<SearchResult>();
        int processed = 0;

        foreach (string file in files)
        {
            token.ThrowIfCancellationRequested();
            int count = 0;
            try
            {
                string text = await File.ReadAllTextAsync(file, Encoding.UTF8, token);
                count = pattern.Matches(text).Count;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // файл зайнятий або недоступний — пропускаємо
            }

            if (count > 0) results.Add(new SearchResult(Path.GetFileName(file), file, count));

            processed++;
            progress?.Report(new SearchProgress(processed, files.Count, file));
        }

        return results.OrderByDescending(r => r.Count).ThenBy(r => r.FilePath).ToList();
    }

    public static string BuildReport(string word, string directory, IEnumerable<SearchResult> results)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Пошук слова \"{word}\" у {directory}");
        sb.AppendLine($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine(new string('=', 60));
        foreach (var r in results)
        {
            sb.AppendLine($"Назва файлу: {r.FileName}");
            sb.AppendLine($"Шлях до файлу: {r.FilePath}");
            sb.AppendLine($"Кількість входження слова: {r.Count}");
            sb.AppendLine(new string('-', 60));
        }
        return sb.ToString();
    }

    // рекурсивний обхід, який не падає на папках без доступу
    private static IEnumerable<string> EnumerateFilesSafe(string root)
    {
        var stack = new Stack<string>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            string dir = stack.Pop();
            string[] files = Array.Empty<string>();
            string[] subdirs = Array.Empty<string>();
            try
            {
                files = Directory.GetFiles(dir);
                subdirs = Directory.GetDirectories(dir);
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
            }
            foreach (string f in files) yield return f;
            foreach (string d in subdirs) stack.Push(d);
        }
    }
}
