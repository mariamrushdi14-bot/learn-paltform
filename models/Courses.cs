using System;
using System.Collections.Generic;
using System.Text;

namespace learn_platform.models
{
    internal class Courses
    {
        public int courseId {  get; set; }
        public string courseName { get; set; }
        public string courseDescription { get; set; }

        public List<Lessons> lessons { get; set; }
    }
}
