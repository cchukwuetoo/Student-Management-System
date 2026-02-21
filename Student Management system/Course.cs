using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise_test
{
    public class Course
    {
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public double Credits { get; set; }

        public Course (string courseCode, string courseName, double credits)
        {
            CourseCode = courseCode;
            CourseName = courseName;
            Credits = credits;
        }
        public void DisplayCourseInfo()
        {
            Console.WriteLine($"{CourseCode}: {CourseName} (Score: {Credits})");
        }
    }
}
