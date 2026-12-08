namespace TextAnalyzer;

// Спільний результат для всіх потоків.
// Words і Lines оновлюються через Interlocked (атомарні операції),
// Punctuation — під захистом Monitor (Enter / Exit).
public class AnalysisResult
{
    private long _words;
    private long _lines;
    private long _punctuation;
    private readonly object _sync = new();

    public long Words => Interlocked.Read(ref _words);
    public long Lines => Interlocked.Read(ref _lines);

    public long Punctuation
    {
        get
        {
            Monitor.Enter(_sync);
            try { return _punctuation; }
            finally { Monitor.Exit(_sync); }
        }
    }

    public void Add(FileStats stats)
    {
        Interlocked.Add(ref _words, stats.Words);
        Interlocked.Add(ref _lines, stats.Lines);

        Monitor.Enter(_sync);
        try
        {
            _punctuation += stats.Punctuation;
        }
        finally
        {
            Monitor.Exit(_sync);
        }
    }
}

public record FileStats(int Words, int Lines, int Punctuation);
