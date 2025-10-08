using System;
using System.Collections.Generic;
using Bogus;

class Program
{
    static void Main(string[] args)
    {
        var random = new Random();
        List<Person> people = new List<Person>();

        // Генерація випадкових об'єктів
        for (int i = 0; i < 10; i++)
        {
            if (random.Next(2) == 0)
            {
                // Студент
                var studentFaker = new Faker<Student>()
                    .RuleFor(s => s.FullName, f => f.Name.FullName())
                    .RuleFor(s => s.University, f => f.Company.CompanyName())
                    .RuleFor(s => s.Year, f => f.Random.Int(1, 6));

                people.Add(studentFaker.Generate());
            }
            else
            {
                // Викладач (рандомно вручну)
                var teacher = new Teacher
                {
                    FullName = $"Dr. {Faker.NameFaker.Name()}",
                    Subject = Faker.CompanyFaker.Name(),
                    ExperienceYears = random.Next(1, 30)
                };

                people.Add(teacher);
            }
        }

        // Вивід інформації
        foreach (var person in people)
        {
            person.PrintInfo();
        }

        // Запис першого об'єкта у файл
        string filePath = "person.json";
        people[0].SaveToFile(filePath);
        Console.WriteLine($"\nSaved first person to file: {filePath}");

        // Читання з файлу
        Type typeToLoad = people[0].GetType(); // Дізнаємось тип, щоб правильно десеріалізувати
        Person loadedPerson = Person.LoadFromFile(filePath, typeToLoad);

        Console.WriteLine("\nLoaded from file:");
        loadedPerson.PrintInfo();
    }
}
