namespace TextAnalyzer;

public static class FileAnalyzer
{
    // . , ; : – — ‒ … ! ? "" '' «» () {} [] <> /
    private static readonly HashSet<char> PunctuationChars = new(".,;:–—‒…!?\"“”'‘’«»(){}[]<>/");

    public static FileStats Analyze(string text)
    {
        if (text.Length == 0) return new FileStats(0, 0, 0);

        // останній перенос рядка не створює нового рядка
        int lines = text.TrimEnd('\r', '\n').Split('\n').Length;
        int words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                        .Count(token => token.Any(char.IsLetterOrDigit));
        int punctuation = text.Count(PunctuationChars.Contains);

        return new FileStats(words, lines, punctuation);
    }
}
