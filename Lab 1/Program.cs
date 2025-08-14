using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_1
{
    internal class Student
    {
        public string Name { get; }
        public List<double> QuizList { get; }
        public List<double> ExamList { get; }
        public List<double> ProjectList { get; }

        public Student(string name, List<double> quizList, List<double> examList, List<double> projectList)
        {
            Name = name;
            QuizList = quizList;
            ExamList = examList;
            ProjectList = projectList;
        }

        public double FinalGrade(double quizWeight, double examWeight, double projectWeight)
        {
            double quizAverage = QuizList.Average();
            double examAverage = ExamList.Average();
            double projectAverage = ProjectList.Average();
            return (quizAverage * quizWeight) + (examAverage * examWeight) + (projectAverage * projectWeight);
        }

        public string LetterGrade(double finalGrade)
        {
            if (finalGrade >= 90) 
                return "A";
            if (finalGrade >= 80)
                return "B";
            if (finalGrade >= 70) 
                return "C";
            if (finalGrade >= 60) 
                return "D";
            return "F";
        }

        public string Remark(string letterGrade)
        {
            switch (letterGrade)
            {
                case "A": 
                    return "Excellent";
                case "B": 
                    return "Good";
                case "C": 
                    return "Average";
                case "D": 
                    return "Below Average";
                default: 
                    return "Failing";
            }
        }

        public override string ToString()
        {
            return $"{Name}";
        }
    }

    internal class Program
    {
        static double PromptForScore(string prompt)
        {
            double score;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out score) && score >= 0 && score <= 100)
                    return score;
                Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
            }
        }

        static List<double> PromptForScores(string label, int count)
        {
            var scores = new List<double>();
            for (int i = 0; i < count; i++)
            {
                scores.Add(PromptForScore($"{label} #{i + 1}: "));
            }
            return scores;
        }

        static void Main(string[] args)
        {
            Console.Write("Enter number of students: ");
            int studentCount = int.Parse(Console.ReadLine());

            Console.Write("Enter number of quizzes: ");
            int quizCount = int.Parse(Console.ReadLine());
            Console.Write("Enter number of exams: ");
            int examCount = int.Parse(Console.ReadLine());
            Console.Write("Enter number of projects: ");
            int projectCount = int.Parse(Console.ReadLine());

            Console.Write("Enter quiz weight (e.g., 0.2 for 20%): ");
            double quizWeight = double.Parse(Console.ReadLine());
            Console.Write("Enter exam weight (e.g., 0.5 for 50%): ");
            double examWeight = double.Parse(Console.ReadLine());
            Console.Write("Enter project weight (e.g., 0.3 for 30%): ");
            double projectWeight = double.Parse(Console.ReadLine());

            var students = new List<Student>();

            for (int i = 0; i < studentCount; i++)
            {
                Console.WriteLine($"\nStudent #{i + 1}:");
                Console.Write("Name: ");
                string name = Console.ReadLine();

                var quizList = PromptForScores("Quiz", quizCount);
                var examList = PromptForScores("Exam", examCount);
                var projectList = PromptForScores("Project", projectCount);

                students.Add(new Student(name, quizList, examList, projectList));
            }

            var results = students
                .Select(s => new
                {
                    Student = s,
                    Final = s.FinalGrade(quizWeight, examWeight, projectWeight)
                })
                .OrderByDescending(r => r.Final)
                .ToList();

            Console.WriteLine("\n--- Student Grades ---");
            foreach (var r in results)
            {
                string letter = r.Student.LetterGrade(r.Final);
                string remark = r.Student.Remark(letter);
                Console.WriteLine($"{r.Student.Name}: {r.Final:F2} ({letter}) - {remark}");
            }

            Console.WriteLine("\nTop 3 Students:");
            foreach (var r in results.Take(3))
            {
                Console.WriteLine($"{r.Student.Name}: {r.Final:F2}");
            }

            Console.WriteLine("\nStudents Below Passing (Final < 60):");
            foreach (var r in results.Where(r => r.Final < 60))
            {
                Console.WriteLine($"{r.Student.Name}: {r.Final:F2}");
            }
        }
    }
}
