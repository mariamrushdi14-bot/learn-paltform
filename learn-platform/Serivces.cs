using System;
using System.Collections.Generic;
using System.Text;

namespace learn_platform
{
   
        internal class StudentService : IStudentService
        {
            public void showStudentData(Students students)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Student id : {students.id}");
                Console.WriteLine($"Sudent name : {students.Firstname} {students.Lastname}");
                Console.WriteLine($"Student level : {students.level}");
                Console.WriteLine("Courses : ");
                foreach (var item in students.enrollments)
                {
                    Console.WriteLine($"-course id : {item.courseID}");
                }

            }
        }
    internal class EnrollmentServiece : InEnrollmentServiece
    {
        public void EnrollStudents(Students students, Courses courses)
        {
            var enrollment = new Enrollment
            {
                studentID = students.id,
                courseID = courses.courseId,
                enrolldata = DateTime.Now,
                progress = 0,

            };
            students.enrollments.Add(enrollment);

        }

    }
}

