public class Student : Person
{
    public string University { get; set; }
    public int Year { get; set; }

    public override void PrintInfo()
    {
        Console.WriteLine($"[Student] {FullName}, University: {University}, Year: {Year}");
    }
}
