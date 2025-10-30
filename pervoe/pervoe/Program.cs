using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // 🔹 Твой путь к исходному файлу
        string inputPath = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\pervoe\pervoe\input.txt";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine("❌ Файл не знайдено!");
            Console.WriteLine($"Перевір шлях: {inputPath}");
            return;
        }

        // 🔹 Путь для сохранения очищенной копии
        string outputPath = Path.Combine(
            Path.GetDirectoryName(inputPath)!,
            Path.GetFileNameWithoutExtension(inputPath) + "_cleaned.txt"
        );

        int totalLines = 0;
        int totalRemovedSpaces = 0;

        // 🔹 Чтение и запись файла
        using (var reader = new StreamReader(inputPath, true))
        using (var writer = new StreamWriter(outputPath, false, new UTF8Encoding(false))) // UTF-8 без BOM
        {
            while (!reader.EndOfStream)
            {
                string? line = reader.ReadLine();
                if (line == null) break;

                int oldLength = line.Length;
                line = line.TrimEnd(' ', '\t');
                totalRemovedSpaces += oldLength - line.Length;

                writer.Write(line);
                writer.Write('\n'); // уніфікований перенос
                totalLines++;
            }
        }

        Console.WriteLine($"✅ Оброблено рядків: {totalLines}");
        Console.WriteLine($"✂️ Видалено пробілів: {totalRemovedSpaces}");
        Console.WriteLine($"📄 Збережено файл: {outputPath}");
    }
}
