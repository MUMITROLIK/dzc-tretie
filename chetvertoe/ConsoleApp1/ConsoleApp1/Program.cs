using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string filePath = @"C:\Users\xq\Desktop\dzc####\dzc#tretie\profile.json";

        Console.WriteLine("1 - Зберегти профіль");
        Console.WriteLine("2 - Завантажити профіль");
        Console.Write("👉 Вибір: ");
        string? choice = Console.ReadLine();

        if (choice == "1")
            SaveProfile(filePath);
        else if (choice == "2")
            LoadProfile(filePath);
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

        [JsonIgnore] // не серіалізується
        public bool IsInternal { get; set; }
    }

    static void SaveProfile(string path)
    {
        var profile = new UserProfile
        {
            Id = 1,
            FullName = "Volodymyr Herasymov",
            Email = "volodymyr@example.com",
            RegisteredUtc = DateTimeOffset.UtcNow,
            IsInternal = false
        };

        string json = JsonSerializer.Serialize(profile, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(path, json);
        Console.WriteLine($"✅ Профіль збережено у файл: {path}");
    }

    static void LoadProfile(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("❌ Файл не знайдено!");
            return;
        }

        string json = File.ReadAllText(path);
        var profile = JsonSerializer.Deserialize<UserProfile>(json);

        if (profile == null)
        {
            Console.WriteLine("❌ Не вдалося зчитати профіль!");
            return;
        }

        Console.WriteLine("📋 Завантажений профіль:");
        Console.WriteLine($"ID: {profile.Id}");
        Console.WriteLine($"Ім'я: {profile.FullName}");
        Console.WriteLine($"Email: {profile.Email}");
        Console.WriteLine($"Дата реєстрації (UTC): {profile.RegisteredUtc:O}");
    }
}
