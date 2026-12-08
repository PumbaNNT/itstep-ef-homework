// Екзаменаційне завдання «Платформа Microsoft .NET та мова програмування C#»
// Завдання 1. Додаток «Словники»
using System.Text;
using Dictionaries;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var storage = new DictionaryStorage(Path.Combine(AppContext.BaseDirectory, "dictionaries"));
string exportFolder = Path.Combine(AppContext.BaseDirectory, "export");
SeedDemo();

while (true)
{
    Console.WriteLine("\n========== СЛОВНИКИ ==========");
    Console.WriteLine("1. Створити словник");
    Console.WriteLine("2. Відкрити словник");
    Console.WriteLine("3. Видалити словник");
    Console.WriteLine("0. Вихід");

    switch (Ask("Ваш вибір: "))
    {
        case "1": CreateDictionary(); break;
        case "2":
            string? type = ChooseDictionary();
            if (type != null) DictionaryMenu(storage.Load(type));
            break;
        case "3": DeleteDictionary(); break;
        case "0": return;
        default: Console.WriteLine("Невідомий пункт меню"); break;
    }
}

void CreateDictionary()
{
    string source = Ask("Мова слів (напр. англійська): ");
    string target = Ask("Мова перекладу (напр. українська): ");
    if (source.Length == 0 || target.Length == 0)
    {
        Console.WriteLine("Мови не можуть бути порожніми");
        return;
    }
    var dictionary = new LanguageDictionary(source, target);
    if (storage.Exists(dictionary.Type))
    {
        Console.WriteLine($"Словник {dictionary.Type} уже існує");
        return;
    }
    storage.Save(dictionary);
    Console.WriteLine($"Створено словник {dictionary.Type}");
}

string? ChooseDictionary()
{
    var list = storage.List().ToList();
    if (list.Count == 0)
    {
        Console.WriteLine("Словників ще немає");
        return null;
    }
    for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i]}");
    Console.WriteLine("0. Назад");
    return int.TryParse(Ask("Номер словника: "), out int n) && n >= 1 && n <= list.Count ? list[n - 1] : null;
}

void DeleteDictionary()
{
    string? type = ChooseDictionary();
    if (type == null) return;
    if (Ask($"Видалити словник {type}? (так/ні): ").Equals("так", StringComparison.OrdinalIgnoreCase))
    {
        storage.Delete(type);
        Console.WriteLine("Словник видалено");
    }
}

// Підменю роботи з конкретним словником; пункт 0 повертає до головного меню
void DictionaryMenu(LanguageDictionary dictionary)
{
    while (true)
    {
        Console.WriteLine($"\n----- Словник {dictionary.Type} (слів: {dictionary.Words.Count}) -----");
        Console.WriteLine("1. Знайти переклад");
        Console.WriteLine("2. Додати слово і переклади");
        Console.WriteLine("3. Додати переклад до слова");
        Console.WriteLine("4. Замінити слово");
        Console.WriteLine("5. Замінити переклад");
        Console.WriteLine("6. Видалити слово");
        Console.WriteLine("7. Видалити переклад");
        Console.WriteLine("8. Експортувати слово у файл");
        Console.WriteLine("9. Показати весь словник");
        Console.WriteLine("0. Назад");

        string choice = Ask("Ваш вибір: ");
        if (choice == "0") return;

        try
        {
            switch (choice)
            {
                case "1":
                    string word = Ask("Слово: ");
                    var found = dictionary.Find(word);
                    Console.WriteLine(found == null ? "Слово не знайдено" : $"{word} — {string.Join(", ", found)}");
                    break;
                case "2":
                    dictionary.AddWord(Ask("Слово: "), Ask("Переклади через кому: ").Split(','));
                    Console.WriteLine("Додано");
                    break;
                case "3":
                    dictionary.AddTranslation(Ask("Слово: "), Ask("Новий переклад: "));
                    Console.WriteLine("Додано");
                    break;
                case "4":
                    dictionary.ReplaceWord(Ask("Слово, яке замінити: "), Ask("Нове слово: "));
                    Console.WriteLine("Замінено");
                    break;
                case "5":
                    string w = Ask("Слово: ");
                    Console.WriteLine("Поточні переклади: " + string.Join(", ", dictionary.Get(w)));
                    dictionary.ReplaceTranslation(w, Ask("Переклад, який замінити: "), Ask("Новий переклад: "));
                    Console.WriteLine("Замінено");
                    break;
                case "6":
                    dictionary.RemoveWord(Ask("Слово: "));
                    Console.WriteLine("Слово та всі його переклади видалено");
                    break;
                case "7":
                    string w2 = Ask("Слово: ");
                    Console.WriteLine("Поточні переклади: " + string.Join(", ", dictionary.Get(w2)));
                    dictionary.RemoveTranslation(w2, Ask("Переклад, який видалити: "));
                    Console.WriteLine("Переклад видалено");
                    break;
                case "8":
                    string path = storage.ExportWord(dictionary, Ask("Слово: "), exportFolder);
                    Console.WriteLine($"Експортовано у файл: {path}");
                    break;
                case "9":
                    foreach (var (key, translations) in dictionary.Words.OrderBy(p => p.Key))
                        Console.WriteLine($"  {key} — {string.Join(", ", translations)}");
                    break;
                default:
                    Console.WriteLine("Невідомий пункт меню");
                    continue;
            }
            storage.Save(dictionary); // кожна зміна одразу зберігається у файл
        }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException or InvalidOperationException)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}

// демо-словник при першому запуску
void SeedDemo()
{
    if (storage.List().Any()) return;
    var demo = new LanguageDictionary("англійська", "українська");
    demo.AddWord("cat", new[] { "кіт", "кішка" });
    demo.AddWord("book", new[] { "книга", "книжка", "бронювати" });
    demo.AddWord("run", new[] { "бігти", "керувати", "запускати" });
    demo.AddWord("house", new[] { "будинок", "дім" });
    storage.Save(demo);

    var reverse = new LanguageDictionary("українська", "англійська");
    reverse.AddWord("кіт", new[] { "cat", "tomcat" });
    reverse.AddWord("книга", new[] { "book" });
    storage.Save(reverse);
}

static string Ask(string prompt)
{
    Console.Write(prompt);
    string? line = Console.ReadLine();
    if (line == null) Environment.Exit(0);
    return line.Trim();
}
