using System;
using System.IO;
using System.Text.Json;

public class Person
{
    public string FullName { get; set; }

    // Метод запису об'єкта у файл
    public virtual void SaveToFile(string path)
    {
        string json = JsonSerializer.Serialize(this, this.GetType());
        File.WriteAllText(path, json);
    }

    // Метод читання об'єкта з файлу
    public static Person LoadFromFile(string path, Type type)
    {
        string json = File.ReadAllText(path);
        return (Person)JsonSerializer.Deserialize(json, type);
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Name: {FullName}");
    }
}
