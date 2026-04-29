using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    private static int counter = 1;

    public int StudentId { get; private set; }
    public string Name { get; private set; }
    public double GPA { get; private set; }
    public string Faculty { get; private set; }

    public Student(double gpa, string faculty)
    {
        Name = "Symbat";
        Faculty = faculty;

        if (gpa >= 0.0 && gpa <= 4.0)
            GPA = gpa;
        else
            GPA = 0.0;

        StudentId = counter++;
    }

    public override string ToString()
    {
        return $"ID: {StudentId}, Name: {Name}, GPA: {GPA}, Faculty: {Faculty}";
    }
}

class Registry
{
    private List<Student> students = new List<Student>();

    public void Add(Student s)
    {
        if (students.Count >= 100)
        {
            Console.WriteLine("Registry is full!");
            return;
        }

        students.Add(s);
        Console.WriteLine("Student added!");
    }

    public void PrintAll()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        foreach (var s in students)
            Console.WriteLine(s);
    }

    public List<Student> GetTopStudents(int n)
    {
        return students
            .OrderByDescending(s => s.GPA)
            .Take(n)
            .ToList();
    }
}

class Program
{
    static void Main()
    {
        Registry registry = new Registry();

        while (true)
        {
            Console.WriteLine("\n1.Add  2.Top  3.Print  4.Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine().Trim();

            if (choice == "1")
            {
                try
                {
                    Console.Write("GPA: ");
                    double gpa = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Faculty: ");
                    string faculty = Console.ReadLine();

                    Student s = new Student(gpa, faculty);
                    registry.Add(s);
                }
                catch
                {
                    Console.WriteLine("Invalid input!");
                }
            }
            else if (choice == "2")
            {
                Console.Write("Enter N: ");
                int n = Convert.ToInt32(Console.ReadLine());

                var top = registry.GetTopStudents(n);

                foreach (var s in top)
                    Console.WriteLine(s);
            }
            else if (choice == "3")
            {
                registry.PrintAll();
            }
            else if (choice == "4")
            {
                Console.WriteLine("Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine("Wrong choice! Enter 1-4 only.");
            }
        }
    }
}