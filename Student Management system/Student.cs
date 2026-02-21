using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise_test
{
    public class Student : Person
    {
        public string Department { get; set; }
        public double GPA { get; set; }
        public List<string> EnrolledCourses { get; set; }
        public Student(string firstName, string lastName, int id, string department, double gpa, List<string> enrolledCourses)
            : base(firstName, lastName, id)
        {
            Department = department;
            GPA = gpa;
            EnrolledCourses = enrolledCourses ?? new List<string>();
        }

        public override void DisplayFullName()
        {
            Console.WriteLine($"{FirstName} {LastName}");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Department : {Department} ");
            Console.WriteLine($"GPA: {GPA:f2} ");
            Console.WriteLine($"Course: {EnrolledCourses.Count} ");
        }
        public void EnrollCourse(Course course)
        {
            if (course != null) 
            {
                EnrolledCourses.Add(course.CourseCode);
                Console.WriteLine($"Succesfully enrolled for {course.CourseName}");

            }
            else
            {
                Console.WriteLine($"Enrollment for {course.CourseName} failed");
            }
        }
        
    }
}
