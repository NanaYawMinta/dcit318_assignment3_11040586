using System;
using System.Collections.Generic;
using System.IO;

namespace StudentGradingApp
{
    // a) Student class
    public class Student
    {
        public int Id;
        public string FullName = "";
        public int Score;

        public string GetGrade()
        {
            if (Score >= 80 && Score <= 100) return "A";
            if (Score >= 70 && Score <= 79) return "B";
            if (Score >= 60 && Score <= 69) return "C";
            if (Score >= 50 && Score <= 59) return "D";
            return "F";
        }
    }

    // b, c) Custom exceptions
    public class InvalidScoreFormatException : Exception 
    { 
        public InvalidScoreFormatException(string msg) : base(msg) { } 
    }

    public class MissingFieldException : Exception 
    { 
        public MissingFieldException(string msg) : base(msg) { } 
    }

    // d) Processor
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();

            using var sr = new StreamReader(inputFilePath);
            string? line;
            int lineNo = 0;
            while ((line = sr.ReadLine()) != null)
            {
                lineNo++;
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',', StringSplitOptions.TrimEntries);
                if (parts.Length < 3) 
                    throw new MissingFieldException($"Line {lineNo}: Expected 3 fields, got {parts.Length}.");

                if (!int.TryParse(parts[0], out int id))
                    throw new FormatException($"Line {lineNo}: Invalid ID format.");

                if (!int.TryParse(parts[2], out int score))
                    throw new InvalidScoreFormatException($"Line {lineNo}: Score '{parts[2]}' is not a valid integer.");

                var s = new Student { Id = id, FullName = parts[1], Score = score };
                students.Add(s);
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using var sw = new StreamWriter(outputFilePath);
            foreach (var s in students)
            {
                sw.WriteLine($"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}");
            }
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                string input = args.Length > 0 ? args[0] : "students_input.txt";
                string output = args.Length > 1 ? args[1] : "students_report.txt";

                var processor = new StudentResultProcessor();
                var students = processor.ReadStudentsFromFile(input);
                processor.WriteReportToFile(students, output);

                Console.WriteLine($"Report written to '{output}' for {students.Count} students.");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Input file was not found. Please ensure the path is correct.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"InvalidScoreFormatException: {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"MissingFieldException: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
