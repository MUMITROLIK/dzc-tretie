using System;
using System.IO;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // 🔹 Основні шляхи
        string baseDir = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\watcher";
        string inboxDir = Path.Combine(baseDir, "inbox");
        string processedDir = Path.Combine(baseDir, "processed");

        Directory.CreateDirectory(inboxDir);
        Directory.CreateDirectory(processedDir);

        Console.WriteLine($"👀 Спостерігач запущено!");
        Console.WriteLine($"📂 Вхідна тека: {inboxDir}");
        Console.WriteLine($"📦 Оброблені файли → {processedDir}");
        Console.WriteLine($"(Натисни Ctrl+C для зупинки)\n");

        using var watcher = new FileSystemWatcher(inboxDir, "*.csv");
        watcher.IncludeSubdirectories = false; // тільки поточна тека
        watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;

        watcher.Created += (s, e) => OnFileDetected(e.FullPath, processedDir);
        watcher.Changed += (s, e) => OnFileDetected(e.FullPath, processedDir);

        watcher.EnableRaisingEvents = true;

        // нескінченне очікування
        while (true)
        {
            Thread.Sleep(1000);
        }
    }

    static void OnFileDetected(string filePath, string processedDir)
    {
        try
        {
            // невелика пауза, щоб файл встиг записатися
            Thread.Sleep(500);

            if (!File.Exists(filePath))
                return;

            string date = DateTime.UtcNow.ToString("yyyyMMdd");
            string name = Path.GetFileNameWithoutExtension(filePath);
            string newFileName = $"{name}-report-{date}.csv";
            string destination = Path.Combine(processedDir, newFileName);

            File.Move(filePath, destination, true);

            Console.WriteLine($"✅ Файл оброблено: {Path.GetFileName(filePath)} → {newFileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Помилка під час обробки {Path.GetFileName(filePath)}: {ex.Message}");
        }
    }
}
