// Синхронізація потоків. Interlocked, Monitor
// Аналіз текстових файлів у директорії: слова, рядки, розділові знаки.
// Кожен файл аналізується в окремому потоці, результати додаються до спільного об'єкта.
using System.Text;
using TextAnalyzer;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string directory = args.Length > 0 ? args[0] : Ask("Шлях до директорії з текстовими файлами: ");
if (!Directory.Exists(directory))
{
    Console.WriteLine("Директорію не знайдено");
    return;
}

string[] files = Directory.GetFiles(directory, "*.txt");
if (files.Length == 0)
{
    Console.WriteLine("У директорії немає .txt файлів");
    return;
}

var total = new AnalysisResult();
var threads = new List<Thread>();

foreach (string file in files)
{
    var thread = new Thread(() =>
    {
        var stats = FileAnalyzer.Analyze(File.ReadAllText(file));
        total.Add(stats);

        // Monitor використовується і для того, щоб рядки звіту різних потоків не перемішувались
        lock (Console.Out)
        {
            Console.WriteLine($"[потік {Environment.CurrentManagedThreadId,3}] {Path.GetFileName(file),-30} " +
                              $"слів: {stats.Words,6}  рядків: {stats.Lines,5}  розділових знаків: {stats.Punctuation,6}");
        }
    });
    threads.Add(thread);
    thread.Start();
}

threads.ForEach(t => t.Join());

Console.WriteLine(new string('-', 90));
Console.WriteLine($"Файлів: {files.Length}");
Console.WriteLine($"Усього слів: {total.Words}");
Console.WriteLine($"Усього рядків: {total.Lines}");
Console.WriteLine($"Усього розділових знаків: {total.Punctuation}");

static string Ask(string prompt)
{
    Console.Write(prompt);
    return (Console.ReadLine() ?? "").Trim().Trim('"');
}
