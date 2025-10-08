public class Teacher : Person
{
    public string Subject { get; set; }
    public int ExperienceYears { get; set; }

    public override void PrintInfo()
    {
        Console.WriteLine($"[Teacher] {FullName}, Subject: {Subject}, Experience: {ExperienceYears} years");
    }
}
