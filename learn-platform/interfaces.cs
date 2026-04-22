using System;
using System.Collections.Generic;
using System.Text;

namespace learn_platform
{
    internal interface IStudentService
    {
        void showStudentData(Students students);

    }
    internal interface InEnrollmentServiece
    {
        public void EnrollStudents(Students students, Courses courses);
    }
}
