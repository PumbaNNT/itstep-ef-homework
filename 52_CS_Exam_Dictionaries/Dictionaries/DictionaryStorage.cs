using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Dictionaries;

// Кожен словник зберігається в окремому JSON-файлі у папці dictionaries
public class DictionaryStorage(string folder)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) // кирилиця без \uXXXX
    };

    public string Folder { get; } = folder;

    public IEnumerable<string> List()
    {
        if (!Directory.Exists(Folder)) return Enumerable.Empty<string>();
        return Directory.GetFiles(Folder, "*.json").Select(Path.GetFileNameWithoutExtension).OfType<string>().OrderBy(n => n);
    }

    public bool Exists(string type) => File.Exists(PathFor(type));

    public void Save(LanguageDictionary dictionary)
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(PathFor(dictionary.Type), JsonSerializer.Serialize(dictionary, Options), Encoding.UTF8);
    }

    public LanguageDictionary Load(string type)
    {
        string json = File.ReadAllText(PathFor(type), Encoding.UTF8);
        var loaded = JsonSerializer.Deserialize<LanguageDictionary>(json, Options)
                     ?? throw new InvalidDataException("Пошкоджений файл словника");
        // після десеріалізації відновлюємо нечутливість ключів до регістру
        loaded.Words = new Dictionary<string, List<string>>(loaded.Words, StringComparer.OrdinalIgnoreCase);
        return loaded;
    }

    public void Delete(string type) => File.Delete(PathFor(type));

    // Експорт слова та його перекладів в окремий файл
    public string ExportWord(LanguageDictionary dictionary, string word, string exportFolder)
    {
        var translations = dictionary.Get(word);
        Directory.CreateDirectory(exportFolder);
        string safeName = string.Concat(word.Split(Path.GetInvalidFileNameChars()));
        string path = Path.Combine(exportFolder, $"{dictionary.Type}_{safeName}.txt");

        var sb = new StringBuilder();
        sb.AppendLine($"Словник: {dictionary.Type}");
        sb.AppendLine($"Слово: {word}");
        sb.AppendLine("Переклади:");
        for (int i = 0; i < translations.Count; i++) sb.AppendLine($"  {i + 1}. {translations[i]}");
        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        return path;
    }

    private string PathFor(string type) => Path.Combine(Folder, $"{type}.json");
}
