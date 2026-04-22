using learn_platform.Interfaces;
using learn_platform.models;
using learn_platform.Service;

namespace learn_platform.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcom in our platform");

            Students students = new Students
            {
                id = 1,
                Firstname = "Ahmed",
                Lastname = "Khaled",
                level= 1,

            };
            Courses courses = new Courses
            {
                courseId = 101,
                courseName = "Database",
                courseDescription = "Great Course"
            };
            InEnrollmentServiece serviece = new EnrollmentServiece();
            IStudentService studentService = new StudentService();

            serviece.EnrollStudents(students, courses);
            studentService.showStudentData(students);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Student enroll successfuly");
            Console.ResetColor();

        }
    }
}
