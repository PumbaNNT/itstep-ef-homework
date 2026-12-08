namespace Dictionaries;

// Словник певного типу (напр. англо-український): слово -> варіанти перекладу
public class LanguageDictionary
{
    public string SourceLanguage { get; set; } = "";
    public string TargetLanguage { get; set; } = "";

    // ключі нечутливі до регістру; порядок перекладів зберігається
    public Dictionary<string, List<string>> Words { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public string Type => $"{SourceLanguage}-{TargetLanguage}";

    public LanguageDictionary() { }

    public LanguageDictionary(string source, string target)
    {
        SourceLanguage = source;
        TargetLanguage = target;
    }

    public void AddWord(string word, IEnumerable<string> translations)
    {
        word = Normalize(word);
        var list = translations.Select(Normalize).Where(t => t.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (word.Length == 0) throw new ArgumentException("Слово не може бути порожнім");
        if (list.Count == 0) throw new ArgumentException("Потрібен хоча б один переклад");

        if (Words.TryGetValue(word, out var existing))
        {
            foreach (var t in list)
                if (!existing.Contains(t, StringComparer.OrdinalIgnoreCase)) existing.Add(t);
        }
        else
        {
            Words[word] = list;
        }
    }

    public void AddTranslation(string word, string translation)
    {
        var list = Get(word);
        translation = Normalize(translation);
        if (translation.Length == 0) throw new ArgumentException("Переклад не може бути порожнім");
        if (list.Contains(translation, StringComparer.OrdinalIgnoreCase)) throw new ArgumentException("Такий переклад уже є");
        list.Add(translation);
    }

    public void ReplaceWord(string oldWord, string newWord)
    {
        var list = Get(oldWord);
        newWord = Normalize(newWord);
        if (newWord.Length == 0) throw new ArgumentException("Слово не може бути порожнім");
        if (!oldWord.Equals(newWord, StringComparison.OrdinalIgnoreCase) && Words.ContainsKey(newWord))
            throw new ArgumentException($"Слово \"{newWord}\" уже є у словнику");
        Words.Remove(oldWord);
        Words[newWord] = list;
    }

    public void ReplaceTranslation(string word, string oldTranslation, string newTranslation)
    {
        var list = Get(word);
        int index = list.FindIndex(t => t.Equals(oldTranslation.Trim(), StringComparison.OrdinalIgnoreCase));
        if (index < 0) throw new KeyNotFoundException($"Переклад \"{oldTranslation}\" не знайдено");
        newTranslation = Normalize(newTranslation);
        if (newTranslation.Length == 0) throw new ArgumentException("Переклад не може бути порожнім");
        list[index] = newTranslation;
    }

    // разом зі словом видаляються всі його переклади
    public void RemoveWord(string word)
    {
        if (!Words.Remove(word.Trim())) throw new KeyNotFoundException($"Слово \"{word}\" не знайдено");
    }

    // не можна видалити останній варіант перекладу
    public void RemoveTranslation(string word, string translation)
    {
        var list = Get(word);
        int index = list.FindIndex(t => t.Equals(translation.Trim(), StringComparison.OrdinalIgnoreCase));
        if (index < 0) throw new KeyNotFoundException($"Переклад \"{translation}\" не знайдено");
        if (list.Count == 1) throw new InvalidOperationException("Не можна видалити останній варіант перекладу. Видаліть слово повністю.");
        list.RemoveAt(index);
    }

    public IReadOnlyList<string>? Find(string word) =>
        Words.TryGetValue(word.Trim(), out var list) ? list : null;

    public List<string> Get(string word) =>
        Words.TryGetValue(word.Trim(), out var list) ? list : throw new KeyNotFoundException($"Слово \"{word}\" не знайдено");

    private static string Normalize(string value) => value.Trim();
}
