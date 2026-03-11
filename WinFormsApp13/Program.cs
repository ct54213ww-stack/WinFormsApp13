using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static string filePath = "subscribers.json";

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Додати абонента");
            Console.WriteLine("2. Показати усіх абонентів");
            Console.Write("-> ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "0":
                    return;

                case "1":
                    AddSubscriber();
                    break;

                case "2":
                    ShowSubscribers();
                    break;
            }
        }
    }

    static List<Subscriber> LoadSubscribers()
    {
        if (!File.Exists(filePath))
            return new List<Subscriber>();

        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<Subscriber>>(json);
    }

    static void SaveSubscribers(List<Subscriber> subs)
    {
        string json = JsonSerializer.Serialize(subs, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(filePath, json);
    }

    static void AddSubscriber()
    {
        var subs = LoadSubscribers();

        Subscriber s = new Subscriber();

        Console.Write("Ім'я: ");
        s.Name = Console.ReadLine();

        Console.Write("Телефон: ");
        s.Phone = Console.ReadLine();

        subs.Add(s);
        SaveSubscribers(subs);

        Console.WriteLine("Абонента додано!");
    }

    static void ShowSubscribers()
    {
        var subs = LoadSubscribers();

        if (subs.Count == 0)
        {
            Console.WriteLine("Список порожній");
            return;
        }

        foreach (var s in subs)
        {
            Console.WriteLine($"Ім'я: {s.Name} | Телефон: {s.Phone}");
        }
    }
}