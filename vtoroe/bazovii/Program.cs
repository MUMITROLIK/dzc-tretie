using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // 🔹 Шлях до конфігураційного файлу
        string configPath = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\config\appsettings.txt";

        // Перевіримо, чи існує папка
        Directory.CreateDirectory(Path.GetDirectoryName(configPath)!);

        // 🔹 Збираємо новий вміст конфігурації в пам’яті
        string[] lines =
        {
            "DB_HOST=localhost",
            "DB_PORT=5432",
            "DEBUG_MODE=true"
        };

        // 🔹 Записуємо у файл ексклюзивно, UTF-8 без BOM
        try
        {
            using (FileStream fs = new FileStream(
                configPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None))
            using (StreamWriter writer = new StreamWriter(fs, new UTF8Encoding(false)))
            {
                foreach (string line in lines)
                {
                    writer.WriteLine(line);
                }

                writer.Flush(); // обов’язково скидаємо буфер перед закриттям
            }

            Console.WriteLine("✅ Конфігурацію успішно оновлено!");
            Console.WriteLine($"📄 Файл: {configPath}");
        }
        catch (IOException ex)
        {
            Console.WriteLine("❌ Помилка запису файлу:");
            Console.WriteLine(ex.Message);
        }
    }
}
