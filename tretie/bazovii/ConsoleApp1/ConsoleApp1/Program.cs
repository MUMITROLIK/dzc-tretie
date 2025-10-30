using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string filePath = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\products_v1.dat";

        Console.WriteLine("1 - Створити двійковий файл (write)");
        Console.WriteLine("2 - Прочитати двійковий файл (read)");
        Console.Write("👉 Введіть дію: ");
        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            WriteBinary(filePath);
        }
        else if (choice == "2")
        {
            ReadBinary(filePath);
        }
        else
        {
            Console.WriteLine("❌ Невідома команда.");
        }
    }

    static void WriteBinary(string path)
    {
        // 🔹 Формат: [MAGC][Version:int32][Products...]
        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs, Encoding.UTF8, false))
        {
            bw.Write(Encoding.ASCII.GetBytes("MAGC")); // Magic
            bw.Write(1); // Version = 1

            // 🔹 3 товари
            bw.Write(1); bw.Write(9.99); bw.Write("Vape Blueberry");
            bw.Write(2); bw.Write(14.49); bw.Write("Vape Mint");
            bw.Write(3); bw.Write(19.99); bw.Write("Vape Mango");
        }

        Console.WriteLine($"✅ Файл створено: {path}");
    }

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
            // Читаємо Magic
            string magic = Encoding.ASCII.GetString(br.ReadBytes(4));
            if (magic != "MAGC")
            {
                Console.WriteLine("❌ Невірний формат файлу (Magic).");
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

                Console.WriteLine($"#{index} → Id: {id}, Назва: {name}, Ціна: {price:F2}");
                index++;
            }
        }
    }
}
