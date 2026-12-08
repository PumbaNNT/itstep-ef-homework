namespace FileCopier;

public static class FileCopyService
{
    private const int BufferSize = 1024 * 1024; // 1 МБ

    // Асинхронне копіювання файлу частинами з повідомленням про прогрес (0..100)
    public static async Task<string> CopyAsync(string sourceFile, string targetDirectory,
        IProgress<int>? progress = null, CancellationToken token = default)
    {
        if (!File.Exists(sourceFile)) throw new FileNotFoundException("Файл не знайдено", sourceFile);
        Directory.CreateDirectory(targetDirectory);

        string targetFile = Path.Combine(targetDirectory, Path.GetFileName(sourceFile));
        if (string.Equals(Path.GetFullPath(sourceFile), Path.GetFullPath(targetFile), StringComparison.OrdinalIgnoreCase))
            throw new IOException("Файл уже знаходиться у цій директорії");

        try
        {
            await using var source = new FileStream(sourceFile, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, useAsync: true);
            await using var target = new FileStream(targetFile, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: true);

            long total = source.Length;
            long copied = 0;
            byte[] buffer = new byte[BufferSize];
            int read;
            progress?.Report(0);

            while ((read = await source.ReadAsync(buffer, token)) > 0)
            {
                await target.WriteAsync(buffer.AsMemory(0, read), token);
                copied += read;
                progress?.Report(total == 0 ? 100 : (int)(copied * 100 / total));
            }
            progress?.Report(100);
        }
        catch (OperationCanceledException)
        {
            File.Delete(targetFile); // недокопійований файл видаляємо
            throw;
        }
        return targetFile;
    }
}
