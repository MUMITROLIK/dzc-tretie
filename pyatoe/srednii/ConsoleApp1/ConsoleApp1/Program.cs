using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    // 🔹 Кеш для debounce (щоб один і той самий файл не оброблявся кілька разів поспіль)
    private static readonly ConcurrentDictionary<string, DateTime> fileEvents = new();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string baseDir = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\watcher";
        string inboxDir = Path.Combine(baseDir, "inbox");
        string processedDir = Path.Combine(baseDir, "processed");
        string errorLog = Path.Combine(baseDir, "errors.log");

        Directory.CreateDirectory(inboxDir);
        Directory.CreateDirectory(processedDir);

        Console.WriteLine($"👀 Спостерігач запущено (середній рівень)");
        Console.WriteLine($"📂 Вхідна тека: {inboxDir}");
        Console.WriteLine($"📦 Оброблені файли → {processedDir}");
        Console.WriteLine($"🧾 Лог помилок → {errorLog}\n");
        Console.WriteLine("(Натисни Ctrl+C для зупинки)\n");

        using var watcher = new FileSystemWatcher(inboxDir, "*.csv");
        watcher.IncludeSubdirectories = true; // 🔹 тепер стежимо і за підпапками
        watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
        watcher.Created += (s, e) => OnFileEvent(e.FullPath, processedDir, errorLog);
        watcher.Changed += (s, e) => OnFileEvent(e.FullPath, processedDir, errorLog);
        watcher.EnableRaisingEvents = true;

        // нескінченний цикл
        while (true)
        {
            Thread.Sleep(1000);
        }
    }

    static void OnFileEvent(string filePath, string processedDir, string errorLog)
    {
        // Debounce: обробляємо лише якщо остання подія для цього файлу була >1 сек тому
        DateTime now = DateTime.UtcNow;
        if (fileEvents.TryGetValue(filePath, out DateTime lastEvent) &&
            (now - lastEvent).TotalMilliseconds < 1000)
        {
            return; // занадто часті події — ігноруємо
        }

        fileEvents[filePath] = now;

        Task.Run(() => ProcessFile(filePath, processedDir, errorLog));
    }

    static void ProcessFile(string filePath, string processedDir, string errorLog)
    {
        string fileName = Path.GetFileName(filePath);

        // кілька спроб, якщо файл заблокований
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                if (!File.Exists(filePath))
                    return;

                Thread.Sleep(500); // невелика пауза

                string date = DateTime.UtcNow.ToString("yyyyMMdd");
                string name = Path.GetFileNameWithoutExtension(filePath);
                string newFileName = $"{name}-report-{date}.csv";
                string destination = Path.Combine(processedDir, newFileName);

                File.Move(filePath, destination, true);

                Console.WriteLine($"✅ [{attempt}] Файл оброблено: {fileName} → {newFileName}");
                return;
            }
            catch (IOException ex)
            {
                // файл може бути зайнятий іншим процесом
                Console.WriteLine($"⚠️  [{attempt}] Файл {fileName} зайнятий. Повтор через 1 сек...");
                Thread.Sleep(1000);

                if (attempt == 3)
                {
                    LogError(errorLog, $"[IO ERROR] {fileName}: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ [{attempt}] Помилка під час обробки {fileName}: {ex.Message}");
                LogError(errorLog, $"[GENERAL ERROR] {fileName}: {ex.Message}");
                return;
            }
        }
    }

    static void LogError(string logPath, string message)
    {
        try
        {
            File.AppendAllText(logPath, $"{DateTime.UtcNow:O} — {message}\n");
        }
        catch
        {
            // якщо навіть лог не вдалося записати — нічого не робимо
        }
    }
}
