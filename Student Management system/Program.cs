using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Practise_test
{
    
    class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();
            bool running = true;
            while (running)
            {
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Course");
                Console.WriteLine("3. Enroll Student in Course");
                Console.WriteLine("4. Unenroll Student in Course");
                Console.WriteLine("5. Display All Students");
                Console.WriteLine("6. Display All Courses");
                Console.WriteLine("7. Generate Student Report");
                Console.WriteLine("8. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        manager.AddStudent();
                        break;
                    case "2":
                        manager.AddCourse();
                        break;
                    case "3":
                        manager.EnrollStudentInCourse();
                        break;
                    case "4":
                        manager.UnenrollStudentFromCourse();
                        break;
                    case "5":
                        manager.DisplayAllStudents();
                        break;
                    case "6":
                        manager.DisplayAllCourses();
                        break;
                    case "7":
                        manager.GenerateStudentReport();
                        break;
                     case "8":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
                if (running)
                {
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }

        }
    }
}
