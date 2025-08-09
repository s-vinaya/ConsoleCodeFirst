using CodeFirstDemo.Models;
using System;
using System.Linq;

namespace CodeFirstDemo
{
    class Program
    {
        static void Main()
        {
            using var context = new AppDbContext();
            context.Database.EnsureCreated(); // Ensures DB and table exist

            // Delete dummy student
            var studentToDelete = context.Students
                .FirstOrDefault(s => s.StudentId == 1 && s.Marks == 0 && s.Department == null);

            if (studentToDelete != null)
            {
                context.Students.Remove(studentToDelete);
                context.SaveChanges();
                Console.WriteLine($"Deleted Student ID: {studentToDelete.StudentId}");
            }

            // Insert if empty
            if (!context.Students.Any())
            {
                var studentsToAdd = new[]
                {
                    
                      new Student { Name = "Cutiee", Department = "IT", Marks = 80 }
                };

                context.Students.AddRange(studentsToAdd);
                context.SaveChanges();
                Console.WriteLine("Students inserted.");
            }

            // Print student count
            Console.WriteLine($"Total students in DB: {context.Students.Count()}");

            // Display all students
            Console.WriteLine("All Students:");
            foreach (var student in context.Students)
            {
                Console.WriteLine($"ID: {student.StudentId}, Name: {student.Name}, Dept: {student.Department}, Marks: {student.Marks}");
            }
        }
    }
}
