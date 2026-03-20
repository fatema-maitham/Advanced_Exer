using System;
using System.Linq;
using _2._1.Data;
using _2._1.Models;
class Program
{
    static void Main(string[] args)
    {
        using var context=new AppDbContext();
        context.Students.RemoveRange(context.Students);
        context.SaveChanges();

        var s1 = new Student
        {
            FirstName = "Mujtaba",
            LastName = "Ali",
            Email = "mujtabaali@gmail.com",
            EnrollmentDate = DateTime.Now
        };
        var s2 = new Student
        {
            FirstName = "Fatema",
            LastName = "Hassan",
            Email = "fatema.hassan@example.com",
            EnrollmentDate = DateTime.Now
        };
        var s3 = new Student
        {
            FirstName = "Sara",
            LastName = "Mohammed",
            Email = "sara.mohammed@example.com",
            EnrollmentDate = DateTime.Now
        };
        // Add both to the context
        context.Students.Add(s1);
        context.Students.Add(s2);
        context.Students.Add(s3);
        context.SaveChanges();

        var allStudents = context.Students.ToList();
        var found = context.Students.Find(1);

        if(found != null)
        {
            found.Email = "mujtabaali1@gmail.com";
            context.SaveChanges();
        }

        foreach(var student in allStudents)
        {
            Console.WriteLine($"{student.Id}: {student.FirstName} {student.LastName} {student.EnrollmentDate}, Email: {student.Email}");
        }

        var toDelete = context.Students.Find(2);
        if(toDelete != null)
        {
            context.Students.Remove(toDelete);
            context.SaveChanges();
        }

        Console.WriteLine("After deletion:");
        var remaining = context.Students.ToList();
        foreach (var student in remaining)
        {
            Console.WriteLine($"{student.Id}: {student.FirstName} {student.LastName} {student.EnrollmentDate}, Email: {student.Email}");
        }
        Console.ReadLine();

    }
}