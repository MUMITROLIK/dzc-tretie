using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string configDir = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\config";
        string configPath = Path.Combine(configDir, "appsettings.txt");
        string tempPath = Path.Combine(configDir, "appsettings.tmp");
        string backupPath = Path.Combine(configDir, "appsettings.bak");

        Directory.CreateDirectory(configDir);

        string[] lines =
        {
            "DB_HOST=localhost",
            "DB_PORT=5432",
            "DEBUG_MODE=true",
            "LOG_LEVEL=info"
        };

        try
        {
            // 🔹 Записуємо новий вміст у тимчасовий файл
            using (FileStream fs = new FileStream(
                tempPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None))
            using (StreamWriter writer = new StreamWriter(fs, new UTF8Encoding(false)))
            {
                foreach (string line in lines)
                {
                    writer.WriteLine(line);
                }
                writer.Flush();
            }

            // 🔹 Атомарна заміна: старий → .bak, новий → appsettings.txt
            File.Replace(tempPath, configPath, backupPath, ignoreMetadataErrors: true);

            Console.WriteLine("✅ Атомарне оновлення виконано!");
            Console.WriteLine($"📄 Основний файл: {configPath}");
            Console.WriteLine($"💾 Резервна копія: {backupPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Помилка під час оновлення:");
            Console.WriteLine(ex.Message);

            // якщо залишився тимчасовий файл — видалимо
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }
}
