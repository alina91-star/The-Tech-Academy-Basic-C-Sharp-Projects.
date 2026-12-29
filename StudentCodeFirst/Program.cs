using System;

namespace StudentCodeFirst
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SchoolContext())
            {
                var student = new Student()
                {
                    StudentName = "Emma Smith"
                };

                // Add the student to the database.
                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Student added successfully!");
                Console.WriteLine("Student name: " + student.StudentName);
            }

            Console.ReadLine();
        }
    }
}