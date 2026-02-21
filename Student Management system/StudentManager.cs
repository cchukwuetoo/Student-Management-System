using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Practise_test
{
    internal class StudentManager
    {
        private List<Student> students;
        private List<Course> courses;
        public StudentManager()
        {
            students = new List<Student>();
            courses = new List<Course>();
        }
        public void AddStudent()
        {
            Console.Write("Enter Student ID: ");
            string idInput = Console.ReadLine();
            int id;
            while (!int.TryParse(idInput, out id))
            {
                Console.Write("Invalid input. Enter numeric Student ID: ");
                idInput = Console.ReadLine();
            }
            if (students.Any(s => s.Id == id))
            {
                Console.WriteLine("A student with this ID already exists");
                return;
            }
            Console.Write("Enter FirstName: ");
            string firstName = Console.ReadLine();
            Console.Write("Enter LastName: ");
            string lastName = Console.ReadLine();
            Console.Write("Enter Department: ");
            string department = Console.ReadLine();
            Console.Write("Enter GPA: ");
            string gpaInput = Console.ReadLine();
            double gpa;
            while (!double.TryParse(gpaInput, out gpa) || gpa < 0.1 || gpa >= 5.0)
            {
                Console.Write("Invalid input. Enter numeric GPA: ");
                gpaInput = Console.ReadLine();
            }

            Student newStudent = new Student(firstName, lastName, id, department, gpa, new List<string>());
            if (newStudent != null)
            {
                students.Add(newStudent);
                Console.WriteLine($"Student {newStudent.FirstName} {newStudent.LastName} added successfully.");
            }
            else
            {
                Console.WriteLine("Invalid student details.");
            }
        }

        public void AddCourse()
        {
            Console.Write("Enter Course Code: ");
            string courseCode = Console.ReadLine();

            if (courses.Any(c => c.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Course with this code already exists!");
                return;
            }

            Console.Write("Enter Course Name: ");
            string courseName = Console.ReadLine();

            Console.Write("Enter Credits: ");
            string creditsInput = Console.ReadLine();
            int credits;
            while (!int.TryParse(creditsInput, out credits) || credits < 1 || credits > 6)
            {
                Console.Write("Invalid input. Enter credits (1-6): ");
                creditsInput = Console.ReadLine();
            }

            Course newCourse = new Course(courseCode, courseName, credits);
            courses.Add(newCourse);
            Console.WriteLine($"Course {newCourse.CourseName} added successfully.");
        }
        public Student GetStudentById()
        {
            Console.Write("Enter Student ID: ");
            string idInput = Console.ReadLine();
            int id;
            while (!int.TryParse(idInput, out id))
            {
                Console.Write("Invalid input. Enter numeric Student ID: ");
                idInput = Console.ReadLine();
            }
            Student student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                return student;
            }
            else
            {
                Console.WriteLine("Student not found.");
                return null;
            }
        }
        public void EnrollStudentInCourse()
        {
            Console.Write("Enter Student ID to enroll in course: ");
            string idInput = Console.ReadLine();
            int id;
            while (!int.TryParse(idInput, out id))
            {
                Console.Write("Invalid input. Enter numeric Student ID: ");
                idInput = Console.ReadLine();
            }
            Student student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }
            Console.Write("Enter Course Code to enroll: ");
            string courseCode = Console.ReadLine();
            Course course = courses.FirstOrDefault(c => c.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase));
            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }
            student.EnrollCourse(course);
           

        }

        public void UnenrollStudentFromCourse()
        {
            Console.Write("Enter Student ID to unenroll from course: ");
            string idInput = Console.ReadLine();
            int id;
            while (!int.TryParse(idInput, out id))
            {
                Console.Write("Invalid input. Enter numeric Student ID: ");
                idInput = Console.ReadLine();
            }

            Student student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            if (student.EnrolledCourses.Count == 0)
            {
                Console.WriteLine($"Student {student.FirstName} {student.LastName} is not enrolled in any courses.");
                return;
            }

            Console.WriteLine($"Enrolled courses for {student.FirstName} {student.LastName}:");
            for (int i = 0; i < student.EnrolledCourses.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {student.EnrolledCourses[i]}");
            }

            Console.Write("Enter Course Code to unenroll: ");
            string courseCode = Console.ReadLine();

            if (student.EnrolledCourses.Contains(courseCode))
            {
                student.EnrolledCourses.Remove(courseCode);
                Console.WriteLine($"Student {student.FirstName} {student.LastName} unenrolled from course {courseCode} successfully.");
            }
            else
            {
                Console.WriteLine("Student is not enrolled in this course.");
            }
        }

        public void DisplayAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students available.");
                return;
            }
            Console.WriteLine("Students List:");
            foreach (var student in students)
            {
               student.DisplayFullName();
                if (student.EnrolledCourses.Count > 0)
                {
                    Console.WriteLine("Courses:");
                    foreach (var course in student.EnrolledCourses)
                    {
                        Console.WriteLine($"- {course}");
                    }
                }
                Console.WriteLine();
            }
        }

        public void DisplayAllCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return;
            }

            Console.WriteLine("Available Courses:");
            Console.WriteLine("--------------------------------------------------");
            foreach (var course in courses)
            {
                Console.WriteLine($"Course Code: {course.CourseCode}");
                Console.WriteLine($"Course Name: {course.CourseName}");
                Console.WriteLine($"Credits: {course.Credits}");

                int enrolledCount = students.Count(s => s.EnrolledCourses.Contains(course.CourseCode));
                Console.WriteLine($"Enrolled Students: {enrolledCount}");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public void GenerateStudentReport()
        {
            Console.Write("Enter Student ID to generate report: ");
            string idInput = Console.ReadLine();
            int id;
            while (!int.TryParse(idInput, out id))
            {
                Console.Write("Invalid input. Enter numeric Student ID: ");
                idInput = Console.ReadLine();
            }

            Student student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("STUDENT REPORT");
            student.DisplayFullName();

            if (student.EnrolledCourses.Count > 0)
            {
                int totalCredits = 0;
                Console.WriteLine("\nEnrolled Courses Details:");
                Console.WriteLine("--------------------------------------------------");

                foreach (var courseCode in student.EnrolledCourses)
                {
                    Course course = courses.FirstOrDefault(c => c.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase));
                    if (course != null)
                    {
                        Console.WriteLine($"Course Code: {course.CourseCode}");
                        Console.WriteLine($"Course Name: {course.CourseName}");
                        Console.WriteLine($"Credits: {course.Credits}");
                        Console.WriteLine("--------------------------------------------------");
                        totalCredits += (int)course.Credits;
                    }
                }

                Console.WriteLine($"\nTotal Credits: {totalCredits}");
            }
            else
            {
                Console.WriteLine("\nNo courses enrolled.");
            }

            Console.WriteLine("========================================================\n");
        }
    }
}
