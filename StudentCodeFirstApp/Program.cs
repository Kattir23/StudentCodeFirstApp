using System;
using StudentCodeFirstApp.Data;   // <--- We imported the Data folder
using StudentCodeFirstApp.Models; // <--- We imported the Models folder

namespace StudentCodeFirstApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SchoolContext())
            {
                Console.WriteLine("Initializing database...");
                
                var newStudent = new Student()
                {
                    FirstName = "Valeria",
                    LastName = "Tovar",
                    DateOfBirth = new DateTime(2000, 1, 1)
                };

                context.Students.Add(newStudent);
                context.SaveChanges();

                Console.WriteLine("Student saved successfully!");
            }
            Console.ReadKey();
        }
    }
}