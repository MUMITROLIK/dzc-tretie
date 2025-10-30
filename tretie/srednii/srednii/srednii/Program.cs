using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string filePathV1 = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\products_v1.dat";
        string filePathV2 = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\products_v2.dat";

        Console.WriteLine("1 - Створити файл v1");
        Console.WriteLine("2 - Створити файл v2");
        Console.WriteLine("3 - Прочитати файл");
        Console.Write("👉 Вибір: ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                WriteBinaryV1(filePathV1);
                break;
            case "2":
                WriteBinaryV2(filePathV2);
                break;
            case "3":
                Console.Write("Введіть шлях до файлу: ");
                string? path = Console.ReadLine();
                if (!string.IsNullOrEmpty(path))
                    ReadBinary(path);
                break;
            default:
                Console.WriteLine("❌ Невірна команда.");
                break;
        }
    }

    // 🔹 Версія 1
    static void WriteBinaryV1(string path)
    {
        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs, Encoding.UTF8, false))
        {
            bw.Write(Encoding.ASCII.GetBytes("MAGC"));
            bw.Write(1); // Version

            bw.Write(1); bw.Write(9.99); bw.Write("Vape Blueberry");
            bw.Write(2); bw.Write(14.49); bw.Write("Vape Mint");
            bw.Write(3); bw.Write(19.99); bw.Write("Vape Mango");
        }

        Console.WriteLine($"✅ Створено файл версії v1: {path}");
    }

    // 🔹 Версія 2 (додаємо Category)
    static void WriteBinaryV2(string path)
    {
        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs, Encoding.UTF8, false))
        {
            bw.Write(Encoding.ASCII.GetBytes("MAGC"));
            bw.Write(2); // Version

            bw.Write(1); bw.Write(9.99); bw.Write("Vape Blueberry"); bw.Write("Fruits");
            bw.Write(2); bw.Write(14.49); bw.Write("Vape Mint"); bw.Write("Menthol");
            bw.Write(3); bw.Write(19.99); bw.Write("Vape Mango"); bw.Write("Tropical");
        }

        Console.WriteLine($"✅ Створено файл версії v2: {path}");
    }

    // 🔹 Читання обох версій
    static void ReadBinary(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("❌ Файл не знайдено!");
            return;
        }

        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
        using (var br = new BinaryReader(fs, Encoding.UTF8, false))
        {
            string magic = Encoding.ASCII.GetString(br.ReadBytes(4));
            if (magic != "MAGC")
            {
                Console.WriteLine("❌ Невірний Magic (очікується 'MAGC').");
                return;
            }

            int version = br.ReadInt32();
            Console.WriteLine($"📦 Версія файлу: {version}");

            int index = 1;
            while (fs.Position < fs.Length)
            {
                int id = br.ReadInt32();
                double price = br.ReadDouble();
                string name = br.ReadString();
                string category = version >= 2 ? br.ReadString() : "(none)";

                Console.WriteLine($"#{index} → Id: {id}, Назва: {name}, Категорія: {category}, Ціна: {price:F2}");
                index++;
            }
        }
    }
}
