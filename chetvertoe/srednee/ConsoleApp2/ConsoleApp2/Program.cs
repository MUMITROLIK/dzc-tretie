using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string filePath = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\profiles.json";

        Console.WriteLine("1 - Зберегти список профілів");
        Console.WriteLine("2 - Завантажити список профілів");
        Console.Write("👉 Вибір: ");
        string? choice = Console.ReadLine();

        if (choice == "1")
            SaveProfileList(filePath);
        else if (choice == "2")
            LoadProfileList(filePath);
        else
            Console.WriteLine("❌ Невірна команда.");
    }

    // 🔹 Модель профілю користувача
    public class UserProfile
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("full_name")]
        public string FullName { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("registered_utc")]
        public DateTimeOffset RegisteredUtc { get; set; }

        [JsonIgnore]
        public bool IsInternal { get; set; }

        // 🔹 нове поле для середнього рівня
        [JsonPropertyName("phone")]
        public string Phone { get; set; } = "N/A"; // дефолтне значення
    }

    static void SaveProfileList(string path)
    {
        var profiles = new List<UserProfile>
        {
            new UserProfile { Id = 1, FullName = "Volodymyr Herasymov", Email = "volodymyr@example.com", RegisteredUtc = DateTimeOffset.UtcNow, Phone = "+358404458772" },
            new UserProfile { Id = 2, FullName = "Anna Petrova", Email = "anna@example.com", RegisteredUtc = DateTimeOffset.UtcNow.AddDays(-2), Phone = "+380937777777" },
            new UserProfile { Id = 3, FullName = "Dmytro Ivanov", Email = "dmytro@example.com", RegisteredUtc = DateTimeOffset.UtcNow.AddDays(-10) } // phone відсутній
        };

        string json = JsonSerializer.Serialize(profiles, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(path, json);
        Console.WriteLine($"✅ {profiles.Count} профілів збережено у файл: {path}");
    }

    static void LoadProfileList(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("❌ Файл не знайдено!");
            return;
        }

        string json = File.ReadAllText(path);
        var profiles = JsonSerializer.Deserialize<List<UserProfile>>(json);

        if (profiles == null)
        {
            Console.WriteLine("❌ Не вдалося зчитати профілі!");
            return;
        }

        Console.WriteLine($"📋 Завантажено {profiles.Count} профілі(в):\n");
        foreach (var p in profiles)
        {
            Console.WriteLine($"ID: {p.Id}");
            Console.WriteLine($"Ім'я: {p.FullName}");
            Console.WriteLine($"Email: {p.Email}");
            Console.WriteLine($"Телефон: {p.Phone}");
            Console.WriteLine($"Зареєстровано (UTC): {p.RegisteredUtc:O}");
            Console.WriteLine(new string('-', 40));
        }
    }
}
