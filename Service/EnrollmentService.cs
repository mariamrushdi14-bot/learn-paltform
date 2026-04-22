using learn_platform.Interfaces;
using learn_platform.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace learn_platform.Service
{
   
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

