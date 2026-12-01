using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

var students = new List<(string Name, double Score, string Grade)>();

Console.WriteLine("=== Student Grading System ===");

while (true)
{
    Console.Write("\nEnter student name (or type 'done' to finish): ");
    string? name = Console.ReadLine()?.Trim();

    if (string.Equals(name, "done", StringComparison.OrdinalIgnoreCase))
        break;

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Name cannot be empty.");
        continue;
    }

    Console.Write($"Enter score for {name} (0-100): ");
    if (!double.TryParse(Console.ReadLine(), out double score) || score < 0 || score > 100)
    {
        Console.WriteLine("Please enter a valid number between 0 and 100.");
        continue;
    }

    string grade = GetLetterGrade(score);
    students.Add((name, score, grade));
    Console.WriteLine($"Recorded: {name} -> {score:F1}% ({grade})");
}

Console.WriteLine("\n=== Class Summary ===");
if (students.Count == 0)
{
    Console.WriteLine("No students were entered.");
}
else
{
    double total = 0;
    foreach (var s in students)
    {
        Console.WriteLine($"{s.Name,-18} {s.Score,6:F1}%   Grade: {s.Grade}");
        total += s.Score;
    }

    double average = total / students.Count;
    Console.WriteLine($"\nClass Average: {average:F1}% ({GetLetterGrade(average)})");

    var csv = new StringBuilder();
    csv.AppendLine("Name,Score,Grade");
    foreach (var s in students)
    {
        string safeName = s.Name.Replace("\"", "\"\"");
        csv.AppendLine($"\"{safeName}\",{s.Score:F1},{s.Grade}");
    }
    csv.AppendLine($"\"Class Average\",{average:F1},{GetLetterGrade(average)}");

    File.WriteAllText("grades.csv", csv.ToString());
    Console.WriteLine("Saved results to grades.csv");
}

static string GetLetterGrade(double score) => score switch
{
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    >= 60 => "D",
    _ => "F"
};